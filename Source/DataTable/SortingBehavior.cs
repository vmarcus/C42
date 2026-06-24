using System.ComponentModel;
using AsyncAwaitBestPractices;
using Avalonia.Controls;
using C42.DataTable;

namespace C42.Behaviors;

public class SortingBehavior : FeatureBehavior<DataGrid>, IFeatureOptionsAware
{
    public override DataGridFeature Feature { get; } = DataGridFeature.Sorting;

    protected override void OnFeatureEnabled()
    {
        var grid = AssociatedObject;
        if (grid == null) return;
        grid.CanUserSortColumns = true;
        grid.Sorting += OnSorting;
    }

    protected override void OnFeatureDisabled()
    {
        var grid = AssociatedObject;
        if (grid == null) return;
        grid.CanUserSortColumns = false;
        grid.Sorting -= OnSorting;
    }

    public void OnFeatureOptionsChanged(DataGrid grid)
    {
    }

    private static void OnSorting(object? sender, DataGridColumnEventArgs e)
    {
        if (sender is not DataGrid grid) return;
        if (grid.Tag is not GridState state) return;

        var column = e.Column;
        // определяем направление
        var newDirection =
            state.SortColumn != column.SortMemberPath ||
            state.SortDirection == ListSortDirection.Descending
                ? ListSortDirection.Ascending
                : ListSortDirection.Descending;

        state.SortColumn = column.SortMemberPath!;
        state.SortDirection = newDirection;

        state.Collection!.Reload()
            .SafeFireAndForget(onException: ex => App.LogUnhandledException(ex, nameof(SortingBehavior)));
    }
}
