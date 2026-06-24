using System;
using System.Collections.Generic;

namespace C42.Filters;

public static class FilterOperatorRegistry
{
    public static IReadOnlyList<FilterOperator> GetOperators(Type? type)
    {
        if (type == null) return [];

        if (type == typeof(string))
            return
            [
                FilterOperator.Equal,
                FilterOperator.NotEqual,
                FilterOperator.StartsWith,
                FilterOperator.EndsWith,
                FilterOperator.Contains,
                FilterOperator.NotContains,
                FilterOperator.In,
                FilterOperator.NotIn
            ];

        if (IsNumeric(type))
            return
            [
                FilterOperator.Equal,
                FilterOperator.NotEqual,
                FilterOperator.GreaterThan,
                FilterOperator.LessThan,
                FilterOperator.GreaterOrEqual,
                FilterOperator.LessOrEqual,
                FilterOperator.In,
                FilterOperator.NotIn
            ];

        if (type == typeof(DateTime) || type == typeof(DateTime?))
            return
            [
                FilterOperator.Equal,
                FilterOperator.GreaterThan,
                FilterOperator.LessThan,
                FilterOperator.GreaterOrEqual,
                FilterOperator.LessOrEqual,
                FilterOperator.In,
                FilterOperator.NotIn
            ];

        return // bool
        [
            FilterOperator.Equal,
            FilterOperator.NotEqual
        ];
    }

    private static bool IsNumeric(Type type)
    {
        type = Nullable.GetUnderlyingType(type) ?? type;

        return type == typeof(int) || type == typeof(uint) ||
               type == typeof(long) || type == typeof(ulong) ||
               type == typeof(short) || type == typeof(ushort) ||
               type == typeof(double) ||
               type == typeof(decimal) ||
               type == typeof(float);
    }
}
