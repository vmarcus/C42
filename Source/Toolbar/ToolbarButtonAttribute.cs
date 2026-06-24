using System;

namespace C42.Toolbar;

[AttributeUsage(AttributeTargets.Method)]
public sealed class ToolbarButtonAttribute(
    ToolbarRegion region,
    string commandProperty,
    string icon,
    string? tooltip,
    int priority = 0,
    string? visibleProperty = null,
    string? enabledProperty = null)
    : ToolbarItemAttribute(region, priority)
{
    public string? CommandProperty { get; } = commandProperty;
    public string? Icon { get; init; } = icon;
    public string? Tooltip { get; init; } = tooltip;
    public string? VisibleProperty { get; init; } = visibleProperty;
    public string? EnabledProperty { get; init; } = enabledProperty;
}
