using System.Collections.Generic;
using System.Threading;
using Avalonia.Collections;
using C42.DataTable;
using C42.Filters;
using C42.Options;
using Microsoft.Extensions.Options;

namespace C42.Services;

public class DependentFilterService(IOptionsMonitor<LocalSettings> monitor) : IDependentFilterService
{
    public void BuildAndExecute(
        GridState state,
        Dictionary<string, object>? row,
        IEnumerable<string> columnNames,
        CancellationToken cancellationToken = default)
    {
        if (row is null)
            return;

        var conditions = new List<FilterCondition>();
        foreach (var columnName in columnNames)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            if (!row.TryGetValue(columnName, out var columnValue))
                continue;

            var columnMetadata = state.Columns?.Find(x => x.Name == columnName);

            conditions.Add(new FilterCondition
            {
                PropertyName = columnName,
                PropertyAlias = columnMetadata?.FieldAlias,
                PropertyIdentity = columnMetadata?.FieldIdentity ?? columnName,
                PropertyType = columnMetadata?.FieldType,
                PropertyDataTypeName = columnMetadata?.DataTypeName,
                Operator = FilterOperator.Equal,
                LogicalOperator = LogicalOperator.None,
                Value = columnValue
            });
        }

        var result = SqlFilterBuilder.Build(conditions, monitor.CurrentValue.Connection.DataProvider);
        state.Filters.Where = result.where;
        state.Filters.Parameters = new AvaloniaDictionary<string, object>(result.parameters);
        state.Filters.RaiseChanged();
    }
}
