using System;
using System.Collections.Generic;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using C42.ViewModels;

namespace C42.Filters;

public partial class FilterCondition : ObservableObject
{
    public string? PropertyName { get; init; }
    public Type? PropertyType { get; init; }
    public string? PropertyAlias { get; init; }
    public string? PropertyIdentity { get; init; }
    public string? PropertyDataTypeName { get; init; }
    public Control? ConditionControl { get; init; }
    public IEnumerable<FilterOperator>? Operators { get; init; }
    public FilterOperator Operator { get; set; }
    public LogicalOperator LogicalOperator { get; init; }
    public ColumnFilterState? Context { get; init; }

    [ObservableProperty]
    private object? _value;

    [RelayCommand]
    private void Remove()
    {
        Context?.DeleteCondition(this);
    }

    partial void OnValueChanged(object? value)
    {
    }
}
