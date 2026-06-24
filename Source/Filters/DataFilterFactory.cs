using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using C42.Metadata;
using C42.ViewModels;

namespace C42.Filters;

public class DataFilterFactory : IFilterControlFactory
{
    public bool CanHandle(ColumnMetadata metadata)
        => metadata.FieldType == typeof(DateTime)
          || metadata.FieldType == typeof(DateTimeOffset)
          || metadata.FieldType == typeof(DateOnly);

    public ColumnFilterState CreateState(ColumnMetadata metadata) => new(metadata, this);

    public Control CreateControl(ColumnFilterState context)
    {
        var width = (double)Application.Current!.FindResource("FilterConditionControlWidth")!;
        var conditionBox = new CalendarDatePicker { Width = width };
        conditionBox.Bind(CalendarDatePicker.SelectedDateProperty, new Binding("Value"));

        return conditionBox;
    }
}
