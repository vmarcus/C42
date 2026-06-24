using System;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using C42.DataTable;
using Microsoft.Extensions.Logging;

namespace C42.DataService;

public partial class DataProvider
{
    public string GetBaseSql(string scriptName)
    {
        var dialect = monitor.CurrentValue.Connection.DataProvider;
        string? result = null;

        if (string.IsNullOrEmpty(dialect))
        {
            const string message = "Primary DB connection is not configured.";
            logger.LogError(message);
            throw new ApplicationException(message);
        }

        var assembly = Assembly.GetExecutingAssembly();
        var baseNameSpace = assembly.GetName().Name!;
        var searchName = scriptName.Replace("/", ".").Replace("\\", ".");

        var resourceName = $"{baseNameSpace}.Scripts.{dialect}.{searchName}.sql";

        try
        {
            using var stream = assembly.GetManifestResourceStream(resourceName);
            using var reader = new StreamReader(stream!);
            result = SqlScriptCleaner.Clean(reader.ReadToEnd());
        }
        catch (Exception e)
        {
            const string message = "Error while loading SQL Script";
            logger.LogError(e, message);
            throw;
        }

        return result;
    }

    public string BuildQuery(string scriptName, GridState gridState, int skip, int size)
    {
        var query = string.Empty;
        var dialect = monitor.CurrentValue.Connection.DataProvider;

        if (dialect.Equals("MSSQL", StringComparison.OrdinalIgnoreCase))
            query = BuildMsSqlQuery(scriptName, gridState, skip, size);
        else if (dialect.Equals("PGSQL", StringComparison.OrdinalIgnoreCase))
            query = BuildPgSqlQuery(scriptName, gridState, skip, size);

        return query;
    }

    private string BuildMsSqlQuery(string scriptName, GridState gridState, int skip, int size)
    {
        var query = GetBaseSql(scriptName);
        if (string.IsNullOrEmpty(query)) return query;

        if (!string.IsNullOrEmpty(gridState.Filters.Where) && gridState.Filters.Parameters.Count != 0)
        {
            var where = gridState.Filters.Where;

            if (query.Contains("WHERE ", StringComparison.OrdinalIgnoreCase))
                query += $" AND {where}";
            else
                query += $" WHERE {where}";
        }

        if (!string.IsNullOrEmpty(gridState.SortColumn))
        {
            query += $" ORDER BY {gridState.SortColumn} " +
                     (gridState.SortDirection == ListSortDirection.Descending
                         ? "DESC"
                         : "ASC");
        }

        query += $" OFFSET {skip} ROWS FETCH NEXT {size} ROWS ONLY";

        return query;
    }

    private string BuildPgSqlQuery(string scriptName, GridState gridState, int skip, int size)
    {
        var query = GetBaseSql(scriptName);
        if (string.IsNullOrEmpty(query)) return query;

        if (!string.IsNullOrEmpty(gridState.Filters.Where) && gridState.Filters.Parameters.Count != 0)
        {
            var where = gridState.Filters.Where;

            if (query.Contains("WHERE ", StringComparison.OrdinalIgnoreCase))
                query += $" AND {where}";
            else
                query += $" WHERE {where}";
        }

        if (!string.IsNullOrEmpty(gridState.SortColumn))
        {
            query += $" ORDER BY {gridState.SortColumn} " +
                     (gridState.SortDirection == ListSortDirection.Descending
                         ? "DESC"
                         : "ASC");
        }

        query += $" LIMIT {size} OFFSET {skip}";

        return query;
    }
}
