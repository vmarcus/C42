using Avalonia.Controls;
using Avalonia.Data;

namespace C42.Metadata.Rules;

public class BoolMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(bool);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        meta.CanSort = true;
        meta.CanFilter = true;
        meta.CanGroup = true;
        meta.CanHide = true;

        return new DataGridCheckBoxColumn
        {
            Header = meta.Name,
            CanUserSort = meta.CanSort,
            Binding = new Binding($"[{meta.Name}]")
        };
    }
}
