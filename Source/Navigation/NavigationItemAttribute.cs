using System;

namespace C42.Navigation;

[AttributeUsage(AttributeTargets.Class)]
public sealed class NavigationItemAttribute(
    string group,
    string title,
    string description,
    string icon,
    NavMenuRegion region,
    int order = 0) : Attribute
{
    public string Group { get; } = group;
    public string Title { get; } = title;
    public string Description { get; } = description;
    public string Icon { get; } = icon;
    public NavMenuRegion Region { get; } = region;
    public int Order { get; } = order;
}
