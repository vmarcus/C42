using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using C42.Metadata;
using C42.DataTable;

namespace C42.DataService;

public interface IDataProvider
{
    Task<List<ColumnMetadata>> GetMetadata(string scriptName, CancellationToken token = default);
    Task<IReadOnlyCollection<Dictionary<string, object>>> GetPage(string sqlName, int skip, int take,
        GridState gridState,
        CancellationToken token = default);
    string GetBaseSql(string scriptName);
    string BuildQuery(string scriptName, GridState gridState, int skip, int size);
}
