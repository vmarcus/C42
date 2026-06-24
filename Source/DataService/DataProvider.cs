using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using C42.Metadata;
using C42.Options;
using Dapper;
using C42.Metadata.Schema;
using C42.DataTable;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Npgsql;
using SqlParser;
using SqlParser.Ast;
using SqlParser.Dialects;

namespace C42.DataService;

public partial class DataProvider(
    ILogger<DataProvider> logger,
    IOptionsMonitor<LocalSettings> monitor,
    ISchemaCache cache)
    : IDataProvider
{
    public async Task<List<ColumnMetadata>> GetMetadata(
        string scriptName,
        CancellationToken cancellationToken = default
        )
    {
        var sql = GetBaseSql(scriptName);
        if (string.IsNullOrEmpty(sql)) return [];

        Dialect parserOptions = monitor.CurrentValue.Connection.DataProvider
            .Equals("MSSQL", StringComparison.OrdinalIgnoreCase)
            ? new MsSqlDialect()
            : new PostgreSqlDialect();
        var ast = new SqlQueryParser().Parse(sql, parserOptions);
        var (fields, print) = GetFieldsIdentity(ast);

        using var connection = CreateConnection();
        if (connection == null) return [];

        var hash = SqlSchemaCacheKey.From(print!);
        if (cache.TryGet(hash, out var metadata)) return metadata!;

        var command = new CommandDefinition(sql, cancellationToken: cancellationToken);
        using var reader = await connection.ExecuteReaderAsync(command);
        if (reader is not DbDataReader dbReader)
            throw new InvalidOperationException("Expected DbDataReader");
        metadata = ReadMetadata(dbReader, scriptName, fields);
        cache.Set(hash, metadata);

        return metadata;
    }

    public async Task<IReadOnlyCollection<Dictionary<string, object>>> GetPage(
        string sqlName,
        int skip,
        int take,
        GridState gridState,
        CancellationToken token = default)
    {
        var result = new List<Dictionary<string, object>>();
        var sql = BuildQuery(sqlName, gridState, skip, take);

        try
        {
            using var connection = CreateConnection();
            if (connection == null) return result;

            var parameters = new DynamicParameters(gridState.Filters.Parameters);
            var command = new CommandDefinition(sql, parameters:parameters, cancellationToken: token);
            using var reader = await connection.ExecuteReaderAsync(command);
            if (reader is not DbDataReader dbReader)
                throw new InvalidOperationException("Expected DbDataReader");

            token.ThrowIfCancellationRequested();

            while (await dbReader.ReadAsync(token))
            {
                token.ThrowIfCancellationRequested();

                var row = new Dictionary<string, object>();

                for (var i = 0; i < dbReader.FieldCount; i++)
                    row.Add(dbReader.GetName(i), dbReader[i]);

                result.Add(row);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            logger.LogDebug("Load page operation cancelled.");
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error while loading data from DB.");
            throw;
        }

        return result;
    }

    private IDbConnection? CreateConnection()
    {
        IDbConnection? connection = null;
        var item = monitor.CurrentValue.Connection;

        if (string.IsNullOrEmpty(item.DataProvider) || string.IsNullOrEmpty(item.ConnectionString))
        {
            const string message = "Primary DB connection is not configured.";
            logger.LogError(message);
            throw new ApplicationException(message);
        }

        try
        {
            if (item.DataProvider.Equals("MSSQL", StringComparison.OrdinalIgnoreCase))
                connection = new SqlConnection(item.ConnectionString);

            if (item.DataProvider.Equals("PGSQL", StringComparison.OrdinalIgnoreCase))
                connection = new NpgsqlConnection(item.ConnectionString);

            connection?.Open();
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed create DB connection.");
            throw;
        }

        return connection;
    }

    private List<ColumnMetadata> ReadMetadata(DbDataReader reader, string scriptName, List<TableField> fields)
    {
        var schema = reader.GetColumnSchema();

        var allVisible = false;
        var gridColumns = monitor.CurrentValue.Appearance.GridColumns;
        if (gridColumns.TryGetValue(scriptName, out var columns))
        {
            var lookup = schema.ToLookup(o => o.ColumnName);
            var sorted = columns.SelectMany(c => lookup[c.Name]).ToList();
            sorted.AddRange(schema.Where(o => columns.All(c => c.Name != o.ColumnName)).ToList());
            schema = new ReadOnlyCollection<DbColumn>(sorted);
        }
        else
        {
            columns = [];
            allVisible = true;
        }

        return schema.Select(col => new ColumnMetadata
        {
            Name = col.ColumnName,
            FieldIdentity = fields.FirstOrDefault(f => f.Identity!.Contains(col.ColumnName))?.Identity ?? col.ColumnName,
            FieldAlias = fields.FirstOrDefault(f => f.Identity!.Contains(col.ColumnName))?.Alias,
            FieldType = col.DataType,
            DataTypeName = col.DataTypeName,
            IsNullable = col.AllowDBNull ?? true,
            NumericScale = col.NumericScale,
            NumericPrecision = col.NumericPrecision,
            IsVisible = allVisible | columns.Any(c => c.Name == col.ColumnName),
            Width = columns.Any(c => c.Name == col.ColumnName)
                ? columns.First(c => c.Name == col.ColumnName).Width
                : null
        }).ToList();
    }

    private static (List<TableField> fields, string? print) GetFieldsIdentity(Sequence<Statement> statements)
    {
        var collection = new List<TableField>();
        var text = string.Empty;

        var select = statements.First() as Statement.Select;
        var body = select?.Query.Body as SetExpression.SelectExpression;
        var from = body?.AsSelect().From;
        var fields = body?.AsSelect().Projection;

        if (fields == null) return (collection, text);

        foreach (var item in fields)
        {
            text += $" {item}";

            switch (item)
            {
                case SelectItem.UnnamedExpression exp:
                {
                    var idents = exp.Expression.As<Expression.CompoundIdentifier>().Idents
                        .Select(part => $"{part.QuoteStyle}{part.Value}{part.QuoteStyle}")
                        .ToList();
                    collection.Add(new TableField
                    {
                        Identity = string.Join(".", idents),
                    });
                    break;
                }
                case SelectItem.ExpressionWithAlias aexp:
                {
                    var idents = aexp.Expression.As<Expression.CompoundIdentifier>().Idents
                        .Select(part => $"{part.QuoteStyle}{part.Value}{part.QuoteStyle}")
                        .ToList();
                    collection.Add(new TableField
                    {
                        Alias = aexp.Alias.ToString(),
                        Identity = string.Join(".", idents),
                    });
                    break;
                }
            }
        }

        if (from == null) return (collection, text);

        text = from.Aggregate(text, (current, item) => current + $" {item}");

        return (collection, text);
    }
}
