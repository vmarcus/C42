using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace C42.DataTable;

public static class DataGridExtensions
{
    public static IEnumerable<DataGridColumnHeader> GetHeaders(this DataGrid grid)
    {
        return grid.GetVisualDescendants()
            .OfType<DataGridColumnHeader>();
    }

    public static DataGridColumnHeader? GetColumnHeader(this DataGrid dataGrid, DataGridColumn column)
    {
        if (dataGrid.GetVisualDescendants()
                .OfType<DataGridColumnHeader>()
                .FirstOrDefault(h => h.Content == column.Header) is { } header)
        {
            return header;
        }

        return null;
    }
}
