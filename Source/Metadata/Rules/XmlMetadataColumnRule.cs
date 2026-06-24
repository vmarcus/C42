using System;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Media;
using C42.Metadata.Converters;

namespace C42.Metadata.Rules;

public class XmlMetadataColumnRule : IMetadataColumnRule
{
    public bool CanHandle(ColumnMetadata meta)
        => string.Equals(meta.DataTypeName, "xml",
            StringComparison.OrdinalIgnoreCase);

    public DataGridColumn Create(ColumnMetadata meta)
    {
        var template = new FuncDataTemplate<object>((item, _) =>
        {
            var tb = new TextBlock
            {
                TextWrapping = TextWrapping.NoWrap,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxWidth = 300
            };

            tb.Bind(TextBlock.TextProperty,
                new Binding($"[{meta.Name}]")
                {
                    Converter = new XmlPreviewConverter(40)
                });

            tb.Bind(ToolTip.TipProperty,
                new Binding($"[{meta.Name}]"));

            return tb;
        });

        meta.CanSort = false;
        meta.CanFilter = false;
        meta.CanGroup = false;
        meta.CanHide = true;

        return new DataGridTemplateColumn
        {
            Header = meta.Name,
            CanUserSort = meta.CanSort,
            CellTemplate = template,
            IsReadOnly = true
        };
    }
}
