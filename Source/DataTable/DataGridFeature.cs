using System;

namespace C42.DataTable;

[Flags]
public enum DataGridFeature
{
    None = 0,
    Sorting = 1,
    Filtering = 2,
    Searching = 4,
    Composition = 8,
    Paging = 16,
    CellValueCopy = 32
}
