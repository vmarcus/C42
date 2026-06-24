using Avalonia.Controls;
using Avalonia.Data;

namespace C42.Metadata.Rules;

public class DefaultTextMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta) => true;

    public DataGridColumn Create(ColumnMetadata meta)
    {
        meta.CanSort = true;
        meta.CanFilter = true;
        meta.CanGroup = true;
        meta.CanHide = true;

        return new DataGridTextColumn
        {
            Header = meta.Name,
            Binding = new Binding($"[{meta.Name}]"),
            CanUserSort = meta.CanSort,
        };
    }
}
