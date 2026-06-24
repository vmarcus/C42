using Avalonia.Controls;
using Avalonia.Data;

namespace C42.Metadata.Rules;

public class NumericMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(decimal)
        || meta.FieldType == typeof(double)
        || meta.FieldType == typeof(float);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        var scale = 2;
        if (meta.NumericPrecision.HasValue && meta.NumericPrecision.Value != 0)
            scale = meta.NumericPrecision.Value;

        meta.CanSort = true;
        meta.CanFilter = true;
        meta.CanGroup = true;
        meta.CanHide = true;

        return new DataGridTextColumn
        {
            Header = meta.Name,
            Binding = new Binding($"[{meta.Name}]")
            {
                StringFormat = $"N{scale}"
            },
            CanUserSort = meta.CanSort,
            CellStyleClasses = { "AlignRight" }
        };
    }
}
