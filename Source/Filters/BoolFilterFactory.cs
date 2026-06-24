using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using C42.Metadata;

namespace C42.Filters;

public class BoolFilterFactory : IFilterControlFactory
{
    private readonly List<bool?> _boolValues = [true, false, null];

    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(bool);

    public ColumnFilterState CreateState(ColumnMetadata metadata) => new(metadata, this);

    public Control CreateControl(ColumnFilterState context)
    {
        var width = (double)Application.Current!.FindResource("FilterConditionControlWidth")!;
        var conditionBox = new ComboBox { Width = width, ItemsSource = _boolValues };
        conditionBox.Bind(SelectingItemsControl.SelectedItemProperty, new Binding("Value"));

        return conditionBox;
    }
}
