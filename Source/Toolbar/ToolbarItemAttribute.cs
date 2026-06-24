using System;

namespace C42.Toolbar;

public abstract class ToolbarItemAttribute(ToolbarRegion region, int priority = 0) : Attribute
{
    public ToolbarRegion Region { get; } = region;
    public int Priority { get; } = priority;
}
