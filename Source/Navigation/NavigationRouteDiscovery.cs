using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace C42.Navigation;

public sealed class NavigationRouteDiscovery : INavigationRouteDiscovery
{
    private readonly Lazy<IReadOnlyList<DiscoveredNavigationItem>> _navigationItems =
        new(LoadNavigationItems);

    public IReadOnlyList<DiscoveredNavigationItem> DiscoverAll()
    {
        return _navigationItems.Value;
    }

    public IReadOnlyList<DiscoveredNavigationItem> Discover(NavMenuRegion region)
    {
        return _navigationItems.Value
            .Where(x => x.Region == region)
            .ToList();
    }

    private static IReadOnlyList<DiscoveredNavigationItem> LoadNavigationItems()
    {
        return Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(INavigationAware).IsAssignableFrom(t))
            .Select(t => new
            {
                Type = t,
                Attr = t.GetCustomAttribute<NavigationItemAttribute>()
            })
            .Where(x => x.Attr != null)
            .Select(x => new DiscoveredNavigationItem(
                x.Type,
                x.Attr!.Group,
                x.Attr.Title,
                x.Attr.Description,
                x.Attr.Icon,
                x.Attr.Region,
                x.Attr.Order))
            .ToList();
    }
}
