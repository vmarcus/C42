using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using C42.Metadata;
using C42.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.Filters;

public partial class ColumnFilterState : ObservableObject
{
    private readonly ColumnMetadata? _metadata;
    private readonly IFilterControlFactory _factory;
    public ObservableCollection<FilterCondition> Conditions { get; } = [];
    public event Action? FilterChanged;

    public ColumnFilterState(ColumnMetadata? metadata, IFilterControlFactory factory)
    {
        _factory = factory;
        _metadata = metadata;
        AddCondition(LogicalOperator.None);
    }

    public void RaiseChanged() => FilterChanged?.Invoke();

    public void DeleteAllConditions()
    {
        Conditions.Clear();
        AddCondition(LogicalOperator.None);
    }

    public void DeleteCondition(FilterCondition condition)
    {
        Conditions.Remove(condition);
    }

    [RelayCommand]
    private void AddAndCondition()
    {
        AddCondition(LogicalOperator.And);
    }

    [RelayCommand]
    private void AddOrCondition()
    {
        AddCondition(LogicalOperator.Or);
    }

    private void AddCondition(LogicalOperator @operator)
    {
        if (Conditions.Count == 0)
            @operator = LogicalOperator.None;

        var control = _factory.CreateControl(this);

        var condition = new FilterCondition
        {
            PropertyName = _metadata?.Name,
            PropertyType = _metadata?.FieldType,
            PropertyAlias = _metadata?.FieldAlias,
            PropertyIdentity = _metadata?.FieldIdentity,
            PropertyDataTypeName = _metadata?.DataTypeName,
            ConditionControl = control,
            Operators = FilterOperatorRegistry.GetOperators(_metadata?.FieldType),
            Operator = FilterOperator.Equal,
            LogicalOperator = @operator,
            Context = this
        };

        Conditions.Add(condition);
    }

    [RelayCommand]
    private void Reset()
    {
        Conditions.Clear();
        AddCondition(LogicalOperator.None);
    }

    [RelayCommand]
    private void Apply()
    {
        RaiseChanged();
    }
}
