using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using C42.Metadata;
using C42.Metadata.Converters;
using C42.ViewModels;

namespace C42.Filters;

public class GuidFilterFactory : IFilterControlFactory
{
    public bool CanHandle(ColumnMetadata meta)
        => meta.FieldType == typeof(Guid);

    public ColumnFilterState CreateState(ColumnMetadata metadata) => new(metadata, this);

    public Control CreateControl(ColumnFilterState context)
    {
        var width = (double)Application.Current!.FindResource("FilterConditionControlWidth")!;
        var conditionBox = new TextBox { Width = width };
        conditionBox.Bind(TextBox.TextProperty, new Binding("Value") {Converter = GuidConverter.Instance});

        return conditionBox;
    }
}
