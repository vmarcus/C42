using System.Collections.Generic;

namespace C42.Navigation;

public interface INavigationRouteDiscovery
{
    IReadOnlyList<DiscoveredNavigationItem> DiscoverAll();

    IReadOnlyList<DiscoveredNavigationItem> Discover(NavMenuRegion region);
}
