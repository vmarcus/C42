using Avalonia.Controls;
using Avalonia.Data;

namespace C42.Metadata.Rules;

public class IntegerMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(short)
        || meta.FieldType == typeof(ushort)
        || meta.FieldType == typeof(int)
        || meta.FieldType == typeof(uint)
        || meta.FieldType == typeof(long)
        || meta.FieldType == typeof(ulong);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        meta.CanSort = true;
        meta.CanFilter = true;
        meta.CanGroup = true;
        meta.CanHide = true;

        return new DataGridTextColumn
        {
            Header = meta.Name,
            Binding = new Binding($"[{meta.Name}]")
            {
                StringFormat = "D"
            },
            CanUserSort = meta.CanSort,
            CellStyleClasses = { "AlignRight" }
        };
    }
}
