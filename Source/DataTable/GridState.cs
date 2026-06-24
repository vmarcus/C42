using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using C42.Metadata;
using C42.Filters;

namespace C42.DataTable;

public sealed class GridState
{
    public VirtualizingCollection? Collection { get; set; }
    public FilterContext Filters { get; set; } = new();
    public string? SortColumn { get; set; }
    public ListSortDirection? SortDirection { get; set;}
    public List<ColumnMetadata>? Columns { get; set; }
    public CancellationTokenSource? Cts { get; set; }
}
