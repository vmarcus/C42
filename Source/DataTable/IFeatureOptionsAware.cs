using Avalonia.Controls;

namespace C42.DataTable;

public interface IFeatureOptionsAware
{
    void OnFeatureOptionsChanged(DataGrid grid);
}
