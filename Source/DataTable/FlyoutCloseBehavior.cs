using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace C42.DataTable;

public static class FlyoutCloseBehavior
{
    public static readonly AttachedProperty<bool> CloseOnClickProperty =
        AvaloniaProperty.RegisterAttached<Button, bool>(
            "CloseOnClick",
            typeof(FlyoutCloseBehavior));

    public static void SetCloseOnClick(Button element, bool value)
        => element.SetValue(CloseOnClickProperty, value);

    public static bool GetCloseOnClick(Button element)
        => element.GetValue(CloseOnClickProperty);

    static FlyoutCloseBehavior()
    {
        CloseOnClickProperty.Changed.Subscribe(args =>
        {
            if (args.Sender is not Button button) return;
            if (args.NewValue.Value!)
                button.Click += OnClick;
            else
                button.Click -= OnClick;
        });
    }

    private static void OnClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Control control) return;

        var presenter = control.FindAncestorOfType<FlyoutPresenter>();

        if (presenter?.Parent is Popup popup)
        {
            popup.IsOpen = false;
        }
    }
}
