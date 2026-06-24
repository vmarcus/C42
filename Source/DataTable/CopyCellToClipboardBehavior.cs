using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AsyncAwaitBestPractices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactivity;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace C42.DataTable;

public sealed class CopyCellToClipboardBehavior : FeatureBehavior<DataGrid>
{
    private object? _currentCellValue;

    protected override void OnAttached()
    {
        base.OnAttached();

        if (AssociatedObject is null) return;

        AssociatedObject.AddHandler(
            InputElement.KeyDownEvent,
            OnKeyDown,
            RoutingStrategies.Tunnel);

        AssociatedObject.DoubleTapped += OnDoubleTapped;

        AssociatedObject.AddHandler(
            InputElement.PointerPressedEvent,
            OnPointerPressed,
            RoutingStrategies.Tunnel);
    }

    protected override void OnDetaching()
    {
        if (AssociatedObject is not null)
        {
            AssociatedObject.RemoveHandler(
                InputElement.PointerPressedEvent,
                OnPointerPressed);

            AssociatedObject.DoubleTapped -= OnDoubleTapped;

            AssociatedObject.RemoveHandler(
                InputElement.KeyDownEvent,
                OnKeyDown);
        }

        base.OnDetaching();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        try
        {
            if (e.Key != Key.C || !e.KeyModifiers.HasFlag(KeyModifiers.Control)) return;

            e.Handled = true;
            CopyCurrentCell().SafeFireAndForget();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to copy cell to clipboard", ex);
        }
    }

    private async Task CopyCurrentCell()
    {
        if (AssociatedObject is null)
            return;

        if (_currentCellValue is null)
            return;

        var topLevel = TopLevel.GetTopLevel(AssociatedObject);

        if (topLevel?.Clipboard is not null)
        {
            await topLevel.Clipboard.SetTextAsync(_currentCellValue.ToString());
        }
    }

    private async void OnDoubleTapped(object? sender, TappedEventArgs e)
    {
        await CopyCurrentCell();
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source is not Control control)
            return;

        var cell = control
            .GetSelfAndVisualAncestors()
            .OfType<DataGridCell>()
            .FirstOrDefault();

        var row = cell?.GetVisualAncestors()
            .OfType<DataGridRow>()
            .FirstOrDefault();

        if (row?.DataContext is null)
            return;

        var presenter = cell?.Parent;

        if (presenter is not Panel panel)
            return;

        int columnIndex;
        if (cell != null)
        {
            columnIndex = panel.Children.IndexOf(cell);

            if (columnIndex < 0)
                return;
        }
        else
            return;

        var columnName = AssociatedObject?.Columns[columnIndex].Header.ToString() ?? "";

        if (row.DataContext is not IDictionary<string, object> data)
            return;

        _currentCellValue = data[columnName];
    }

    public override DataGridFeature Feature { get; } = DataGridFeature.CellValueCopy;
}
