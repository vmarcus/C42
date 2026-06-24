using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.VisualTree;
using C42.DataTable;
using Microsoft.Extensions.Options;
using C42.Filters;
using C42.Metadata;
using C42.Options;
using C42.Toolbar;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;

namespace C42.Behaviors;

public class FilteringBehavior : FeatureBehavior<DataGrid>, IFeatureOptionsAware
{
    private readonly IEnumerable<IFilterControlFactory>? _filters;
    private readonly IOptionsMonitor<LocalSettings> _monitor;
    private readonly IToolbarHost _toolbar;
    private IDisposable? _resetFiltersButton;
    private IAsyncRelayCommand? _resetFiltersCommand;

    public static readonly AttachedProperty<ColumnFilterState?>
        FilterProperty = AvaloniaProperty.RegisterAttached<DataGridColumn, ColumnFilterState?>(
                "Filter", typeof(FilteringBehavior));
    public static ColumnFilterState? GetFilter(DataGridColumn column)
        => column.GetValue(FilterProperty);
    public static void SetFilter(DataGridColumn column, ColumnFilterState value)
        => column.SetValue(FilterProperty, value);
    public override DataGridFeature Feature { get; } = DataGridFeature.Filtering;

    public FilteringBehavior()
    {
        _filters = Ioc.Default.GetRequiredService<IEnumerable<IFilterControlFactory>>();
        _monitor = Ioc.Default.GetRequiredService<IOptionsMonitor<LocalSettings>>();
        _toolbar = Ioc.Default.GetRequiredService<IToolbarHost>();
    }

    protected override void OnAttached()
    {
        base.OnAttached();

        var grid = AssociatedObject;
        if (grid?.Tag is not GridState gridState) return;

        _resetFiltersCommand = new AsyncRelayCommand(
            ResetAllFilters,
            () => gridState.Filters.Parameters.Count != 0);

        _resetFiltersButton = _toolbar.Push(
            new ToolbarContext(
                [
                    new ToolbarButtonItem(
                        region: ToolbarRegion.Contextual,
                        text: "Reset Filters",
                        command: _resetFiltersCommand,
                        priority: 2,
                        icon: "\uE777",
                        tooltip: "Сброс всех фильтров"
                    )
                ]
            ));
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();

        _resetFiltersButton?.Dispose();
        _resetFiltersButton = null;
    }

    protected override void OnFeatureEnabled()
    {
        var grid = AssociatedObject;
        if (grid == null) return;

        grid.Loaded += (sender, e) => EnsureFilters(grid);
    }

    protected override void OnFeatureDisabled()
    {
    }

    public void OnFeatureOptionsChanged(DataGrid grid)
    {
    }

    private Task ResetAllFilters()
    {
        var grid = AssociatedObject;
        if (grid == null) return Task.CompletedTask;

        foreach (var column in grid.Columns)
        {
            var filterState = GetFilter(column);

            var hasFilter = filterState != null && filterState.Conditions.Any(c => c.Value != null);
            ResetFilterButtonClass(grid, column, hasFilter);
            filterState?.DeleteAllConditions();
        }

        if (grid.Tag is not GridState gridState) return Task.CompletedTask;

        gridState.Filters.Where = string.Empty;
        gridState.Filters.Parameters = [];
        gridState.Collection?.Reload();

        return Task.CompletedTask;
    }

    private void EnsureFilters(DataGrid grid)
    {
        if (grid.Tag is not GridState gridState) return;

        foreach (var column in grid.Columns)
        {
            var metadata = gridState.Columns?.FirstOrDefault(x => x.Name == (string)column.Header);
            if (metadata is { CanFilter: false }) continue;

            if (GetFilter(column) is not null) continue;

            var filterState = CreateColumnFilterState(column, metadata);
            SetFilter(column, filterState);

            var header = grid.GetColumnHeader(column);
            if (header is null) continue;
            header.Tag = filterState;

            filterState.FilterChanged -= OnColumnFilterChanged;
            filterState.FilterChanged += OnColumnFilterChanged;
        }
    }

    private void OnColumnFilterChanged()
    {
        var grid = AssociatedObject;
        if (grid == null) return;

        foreach (var column in grid.Columns)
        {
            var filterState = GetFilter(column);
            if (filterState == null) continue;

            var hasFilter = filterState.Conditions.Any(c => c.Value != null);
            UpdateFilterButtonClass(grid, column, hasFilter);
        }

        var filters = grid.Columns
            .Select(GetFilter)
            .Where(x => x != null)
            .SelectMany(x => x!.Conditions)
            .Where(x => x.Value != null)
            .ToList();

        var result = SqlFilterBuilder.Build(filters, _monitor.CurrentValue.Connection.DataProvider);

        if (grid.Tag is not GridState gridState) return;

        gridState.Filters.Where = result.where;
        gridState.Filters.Parameters = new AvaloniaDictionary<string, object>(result.parameters);
        gridState.Filters.RaiseChanged();
        _resetFiltersCommand?.NotifyCanExecuteChanged();
    }

    private static void ResetFilterButtonClass(DataGrid grid, DataGridColumn column, bool hasFilter)
    {
        var header = grid.GetColumnHeader(column);

        var filterButton = header?.GetVisualDescendants()
            .OfType<Button>()
            .FirstOrDefault(x => x.Name == "FilterButton");

        if (filterButton == null) return;

        if (hasFilter)
            filterButton.Classes.Remove("has-filter");
    }

    private static void UpdateFilterButtonClass(DataGrid grid, DataGridColumn column, bool hasFilter)
    {
        var header = grid.GetColumnHeader(column);

        var filterButton = header?.GetVisualDescendants()
            .OfType<Button>()
            .FirstOrDefault(x => x.Name == "FilterButton");

        if (filterButton == null) return;

        if (hasFilter)
            filterButton.Classes.Add("has-filter");
        else
            filterButton.Classes.Remove("has-filter");
    }

    private ColumnFilterState CreateColumnFilterState(DataGridColumn? column, ColumnMetadata? metadata)
    {
        if (_filters == null)
            throw new InvalidOperationException("Filters collection is not initialized.");

        foreach (var filter in _filters)
        {
            if (metadata != null && filter.CanHandle(metadata))
                return filter.CreateState(metadata);
        }
        throw new InvalidOperationException("No filter found for column.");
    }
}
