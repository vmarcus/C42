using System;

namespace C42.Navigation;

public sealed record DiscoveredNavigationItem(
    Type Source,
    string Group,
    string Title,
    string Description,
    string Icon,
    NavMenuRegion Region,
    int Order);
