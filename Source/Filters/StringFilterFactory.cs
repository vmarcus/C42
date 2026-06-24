using System;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using C42.Metadata;
using C42.ViewModels;

namespace C42.Filters;

public class StringFilterFactory : IFilterControlFactory
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(string);

    public ColumnFilterState CreateState(ColumnMetadata metadata) => new(metadata, this);

    public Control CreateControl(ColumnFilterState context)
    {
        var width = (double)Application.Current!.FindResource("FilterConditionControlWidth")!;
        var conditionBox = new TextBox { Width = width };
        conditionBox.Bind(TextBox.TextProperty, new Binding("Value"));

        return conditionBox;
    }
}
