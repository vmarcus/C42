using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using C42.Metadata;
using C42.ViewModels;

namespace C42.Filters;

public class IntegerFilterFactory : IFilterControlFactory
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(int)
        || meta.FieldType == typeof(long)
        || meta.FieldType == typeof(uint)
        || meta.FieldType == typeof(ulong)
        || meta.FieldType == typeof(short)
        || meta.FieldType == typeof(ushort)
        || meta.FieldType == typeof(byte);

    public ColumnFilterState CreateState(ColumnMetadata metadata) => new(metadata, this);

    public Control CreateControl(ColumnFilterState context)
    {
        var width = (double)Application.Current!.FindResource("FilterConditionControlWidth")!;
        var conditionBox = new TextBox { Width = width };
        conditionBox.Bind(TextBox.TextProperty, new Binding("Value"));

        return conditionBox;
    }
}
