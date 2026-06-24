using System;
using Avalonia.Controls;
using Avalonia.Data;
using C42.Metadata.Converters;

namespace C42.Metadata.Rules;

public class GuidMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta) => meta.FieldType == typeof(Guid);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        meta.CanSort = false;
        meta.CanFilter = true;
        meta.CanGroup = true;
        meta.CanHide = true;

        return new DataGridTextColumn
        {
            Header = meta.Name,
            Binding = new Binding($"[{meta.Name}]")
            {
                Converter = GuidConverter.Instance,
            },
            CanUserSort = meta.CanSort,
            CellStyleClasses = { "AlignLeft" }
        };
    }
}
