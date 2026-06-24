using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace C42.Toolbar;

public sealed partial class ToolbarButtonItem : ToolbarItem
{
    public string Text { get; }
    public object? Icon { get; }
    public string? Tooltip { get; }
    public IRelayCommand Command { get; }

    public ToolbarButtonItem(
        ToolbarRegion region,
        string text,
        IRelayCommand command,
        int priority = 0,
        object? icon = null,
        string? tooltip = null)
        : base(region, priority)
    {
        Text = text;
        Command = command;
        Icon = icon;
        Tooltip = tooltip;
    }
}
