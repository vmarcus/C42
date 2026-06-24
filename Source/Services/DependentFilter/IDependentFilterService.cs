using System.Collections.Generic;
using System.Threading;
using C42.DataTable;

namespace C42.Services;

public interface IDependentFilterService
{
    void BuildAndExecute(
        GridState state,
        Dictionary<string, object>? row,
        IEnumerable<string> columnNames,
        CancellationToken cancellationToken = default);
}
