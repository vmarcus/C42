using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using AsyncAwaitBestPractices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using C42.Options;
using C42.Services;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace C42.DataTable;

public class CompositionBehavior : FeatureBehavior<DataGrid>, IFeatureOptionsAware
{
    public override DataGridFeature Feature { get; } = DataGridFeature.Composition;

    private static readonly List<string> TrackedProperties = ["IsVisible", "Width"];
    private static readonly Debouncer Debouncer = new();
    private readonly IWritableOptions<LocalSettings> _options;

    private static readonly AttachedProperty<string> ScriptNameProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, string>("ScriptName", typeof(CompositionBehavior));

    public CompositionBehavior()
    {
        _options = Ioc.Default.GetRequiredService<IWritableOptions<LocalSettings>>();
    }

    protected override void OnFeatureEnabled()
    {
        var grid = AssociatedObject;
        if (grid == null) return;

        grid.CanUserReorderColumns = true;
        grid.CanUserResizeColumns = true;

        grid.Columns.CollectionChanged += OnColumnsCollectionChanged;
        grid.Loaded += AddMenuVisibility;
        grid.ColumnReordered += OnColumnReordered;
    }

    protected override void OnFeatureDisabled()
    {
        var grid = AssociatedObject;
        if (grid == null) return;
        foreach (var header in grid.GetHeaders())
        {
            header.Classes.Remove("MenuVisible");
        }

        grid.CanUserReorderColumns = false;
        grid.CanUserResizeColumns = false;

        grid.Loaded -= AddMenuVisibility;
        grid.Columns.CollectionChanged -= OnColumnsCollectionChanged;
        grid.ColumnReordered -= OnColumnReordered;
    }

    public void OnFeatureOptionsChanged(DataGrid grid)
    {
        var scriptName = grid.GetOption(FeatureOptionKeys.ScriptName, string.Empty);
        if (grid.GetValue(ScriptNameProperty) != scriptName)
            grid.SetValue(ScriptNameProperty, scriptName);
    }

    private void OnColumnsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems == null) return;
        foreach (DataGridColumn column in e.NewItems)
        {
            column.PropertyChanged += ColumnPropertyChanged;
        }
    }

    private void AddMenuVisibility(object? sender, RoutedEventArgs e)
    {
        var grid = AssociatedObject;
        if (grid == null) return;

        foreach (var header in grid.GetHeaders())
        {
            header.Classes.Add("MenuVisible");
        }
    }

    private void ColumnPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        var grid = AssociatedObject;
        if (grid == null) return;

        if (!TrackedProperties.Contains(e.Property.Name)) return;

        switch (e.Property.Name)
        {
            case nameof(DataGridColumn.IsVisible):
                SaveComposition(grid);
                break;
            case nameof(DataGridColumn.Width):
                Debouncer.RunAsync(ct =>
                {
                    SaveComposition(grid);
                    return Task.CompletedTask;
                }).SafeFireAndForget(onException: ex =>
                    App.LogUnhandledException(ex, nameof(CompositionBehavior)));
                break;
        }
    }

    private void OnColumnReordered(object? sender, DataGridColumnEventArgs e)
    {
        if (sender is not DataGrid grid) return;
        SaveComposition(grid);
    }

    private void SaveComposition(DataGrid grid)
    {
        if (grid.Tag is GridState { Columns: not null } state)
        {
            foreach (var column in state.Columns)
            {
                column.IsVisible = grid.Columns
                    .FirstOrDefault(c => (string)c.Header == column.Name)?.IsVisible ?? false;
                column.Width = grid.Columns
                    .FirstOrDefault(c => (string)c.Header == column.Name)?.ActualWidth ?? 0;
            }
        }

        var visibleColumns = grid.Columns
            .Where(c => c.IsVisible)
            .OrderBy(c => c.DisplayIndex)
            .Select(c => new GridColumn((string)c.Header, c.ActualWidth))
            .ToList();

        var appearance = _options.Value.Appearance;
        if (grid.Name == null) return;
        appearance.GridColumns[grid.GetValue(ScriptNameProperty)] = visibleColumns;
        _options.Update(opt => opt.Appearance = appearance);
    }
}
