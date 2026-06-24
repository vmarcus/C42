using System;

namespace C42.Navigation;

public class RouteItem
{
    public string? Group { get; init; }
    public string? Title { get; init; }
    public string? Description { get; init; }
    public Type? Source { get; init; }
    public int Order { get; init; }
}
