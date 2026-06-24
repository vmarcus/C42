using System;
using Avalonia.Controls;
using Avalonia.Data;
using C42.Metadata.Converters;

namespace C42.Metadata.Rules;

public class BlobMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(byte[])
           || string.Equals(meta.DataTypeName, "varbinary", StringComparison.OrdinalIgnoreCase)
           || string.Equals(meta.DataTypeName, "image", StringComparison.OrdinalIgnoreCase)
           || string.Equals(meta.DataTypeName, "blob", StringComparison.OrdinalIgnoreCase);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        meta.CanSort = false;
        meta.CanFilter = false;
        meta.CanGroup = false;
        meta.CanHide = true;

        return new DataGridTextColumn
        {
            Header = meta.Name,
            Binding = new Binding($"[{meta.Name}]")
            {
                Converter = BlobSizeConverter.Instance
            },
            IsReadOnly = true,
            CanUserSort = meta.CanSort,
        };
    }
}
