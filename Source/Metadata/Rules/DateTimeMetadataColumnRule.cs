using System;
using Avalonia.Controls;
using Avalonia.Data;

namespace C42.Metadata.Rules;

public class DateTimeMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(DateTime)
        || meta.FieldType == typeof(DateTimeOffset)
        || meta.FieldType == typeof(DateOnly);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        var format = string.Empty;
        if (meta.FieldType == typeof(DateOnly))
            format = "dd.MM.yyyy";
        else if (meta.FieldType == typeof(DateTimeOffset))
            format = "dd.MM.yyyy HH:mm zzz";
        else if (meta.FieldType == typeof(DateTime))
            format = "dd.MM.yyyy HH:mm";

        meta.CanSort = true;
        meta.CanFilter = true;
        meta.CanGroup = true;
        meta.CanHide = true;

        return new DataGridTextColumn
        {
            Header = meta.Name,
            Binding = new Binding($"[{meta.Name}]")
            {
                StringFormat = format
            },
            CanUserSort = meta.CanSort,
            CellStyleClasses = { "AlignRight" }
        };
    }
}
