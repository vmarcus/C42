using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace C42.Filters;

public static class SqlFilterBuilder
{
    public static (string where, Dictionary<string, object> parameters) Build(IEnumerable<FilterCondition> filters,
        string provider = "MSSQL")
    {
        var conditions = new List<string>();
        var parameters = new Dictionary<string, object>();

        var i = 0;
        var isPg = provider.Equals("PGSQL", StringComparison.OrdinalIgnoreCase);

        var filterGroups = filters
            .Where(f => f.Value != null)
            .GroupBy(f => f.PropertyIdentity)
            .ToArray();

        foreach (var group in filterGroups)
        {
            var groupConditions = new List<string>();

            foreach (var f in group)
            {
                var paramName = $"@p{i++}";
                var propertyName = f.PropertyIdentity;

                var mappedValue = MapValueToColumnType(
                    f.Value,
                    f.PropertyType,
                    f.PropertyDataTypeName,
                    provider);

                var inValues = f.Operator is FilterOperator.In or FilterOperator.NotIn
                    ? MapInValues(mappedValue, f.PropertyType, f.PropertyDataTypeName, provider)
                    : null;

                var isEmptyInValues = inValues is Array arr && arr.Length == 0;

                var condition = f.Operator switch
                {
                    FilterOperator.Equal => $"{propertyName} = {paramName}",
                    FilterOperator.NotEqual => $"{propertyName} <> {paramName}",

                    FilterOperator.GreaterThan => $"{propertyName} > {paramName}",
                    FilterOperator.LessThan => $"{propertyName} < {paramName}",

                    FilterOperator.GreaterOrEqual => $"{propertyName} >= {paramName}",
                    FilterOperator.LessOrEqual => $"{propertyName} <= {paramName}",

                    FilterOperator.Contains => $"{propertyName} LIKE {paramName}",
                    FilterOperator.NotContains => $"{propertyName} NOT LIKE {paramName}",

                    FilterOperator.StartsWith or FilterOperator.EndsWith => $"{propertyName} LIKE {paramName}",

                    FilterOperator.In when isEmptyInValues => "1 = 0",
                    FilterOperator.NotIn when isEmptyInValues => "1 = 1",

                    FilterOperator.In => isPg
                        ? $"{propertyName} = ANY({paramName})"
                        : $"{propertyName} IN {paramName}",

                    FilterOperator.NotIn => isPg
                        ? $"{propertyName} <> ALL({paramName})"
                        : $"{propertyName} NOT IN {paramName}",

                    _ => throw new NotSupportedException()
                };

                var value = f.Operator switch
                {
                    FilterOperator.StartsWith => $"{mappedValue}%",
                    FilterOperator.EndsWith => $"%{mappedValue}",

                    FilterOperator.In => inValues!,
                    FilterOperator.NotIn => inValues!,

                    FilterOperator.Contains => $"%{mappedValue}%",
                    FilterOperator.NotContains => $"%{mappedValue}%",

                    _ => mappedValue
                };

                switch (f.LogicalOperator)
                {
                    case LogicalOperator.None:
                        groupConditions.Add($"{condition}");
                        break;
                    case LogicalOperator.And:
                        groupConditions.Add($" AND {condition}");
                        break;
                    case LogicalOperator.Or:
                        groupConditions.Add($" OR {condition}");
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(filters));
                }

                if (value != null && !isEmptyInValues)
                    parameters[paramName] = value;
            }

            conditions.Add(filterGroups.Length > 1
                ? $"({string.Join("", groupConditions)})"
                : string.Join("", groupConditions));
        }

        return (string.Join(" AND ", conditions), parameters);
    }

    private static object? MapValueToColumnType(
        object? rawValue,
        Type? propertyType,
        string? propertyDataTypeName,
        string provider)
    {
        if (rawValue == null) return null;

        var targetType = Nullable.GetUnderlyingType(propertyType ?? typeof(object)) ?? propertyType;

        if (targetType == null || targetType == typeof(object))
            targetType = ResolveTypeFromDataTypeName(propertyDataTypeName, provider);

        if (targetType == null || targetType.IsInstanceOfType(rawValue)) return rawValue;

        if (rawValue is string s && string.IsNullOrWhiteSpace(s)) return null;

        if (targetType == typeof(Guid)) return Guid.Parse(rawValue.ToString()!);
        if (targetType == typeof(DateTime)) return DateTime.Parse(rawValue.ToString()!, CultureInfo.InvariantCulture);
        if (targetType == typeof(DateOnly)) return DateOnly.Parse(rawValue.ToString()!, CultureInfo.InvariantCulture);
        if (targetType == typeof(TimeOnly)) return TimeOnly.Parse(rawValue.ToString()!, CultureInfo.InvariantCulture);
        if (targetType == typeof(bool))
        {
            var text = rawValue.ToString()!.Trim().ToLowerInvariant();
            return text switch
            {
                "1" or "true" or "t" or "yes" or "y" => true,
                "0" or "false" or "f" or "no" or "n" => false,
                _ => Convert.ChangeType(rawValue, targetType, CultureInfo.InvariantCulture)
            };
        }

        return targetType.IsEnum
            ? Enum.Parse(targetType, rawValue.ToString()!, ignoreCase: true)
            : Convert.ChangeType(rawValue, targetType, CultureInfo.InvariantCulture);
    }

    private static object[] MapInValues(
        object? rawValue,
        Type? propertyType,
        string? propertyDataTypeName,
        string provider)
    {
        switch (rawValue)
        {
            case null:
                return [];
            case string s:
                return s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(v => MapValueToColumnType(v, propertyType, propertyDataTypeName, provider)!)
                    .ToArray();
        }

        if (rawValue is IEnumerable items and not string)
        {
            return (from object? item in items
                    select MapValueToColumnType(item, propertyType, propertyDataTypeName, provider))
                    .ToArray();
        }

        return new[]
        {
            MapValueToColumnType(rawValue, propertyType, propertyDataTypeName, provider)!
        };
    }

    private static Type? ResolveTypeFromDataTypeName(string? dataTypeName, string provider)
    {
        if (string.IsNullOrWhiteSpace(dataTypeName)) return null;

        var name = dataTypeName.ToLowerInvariant();

        if (name.Contains("uuid") || name.Contains("uniqueidentifier")) return typeof(Guid);
        if (name is "bit" or "bool" or "boolean") return typeof(bool);

        if (name.Contains("bigint")) return typeof(long);
        if (name.Contains("smallint")) return typeof(short);
        if (name.Contains("tinyint")) return typeof(byte);
        if (name.Contains("int")) return typeof(int);

        if (name.Contains("numeric") || name.Contains("decimal") || name.Contains("money")) return typeof(decimal);
        if (name.Contains("double")) return typeof(double);
        if (name.Contains("real") || name.Contains("float")) return typeof(float);

        if (name == "date") return typeof(DateOnly);
        if (name.Contains("time") && !name.Contains("timestamp")) return typeof(TimeOnly);
        if (name.Contains("timestamp") || name.Contains("datetime")) return typeof(DateTime);

        if (name.Contains("char") || name.Contains("text") || name.Contains("xml") || name.Contains("json"))
            return typeof(string);

        return null;
    }
}
