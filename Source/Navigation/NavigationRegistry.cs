using System.Collections.Generic;
using System.Threading;

namespace C42.Navigation;

public sealed class NavigationRegistry(
    INavigationService navigationService,
    INavigationRouteDiscovery navigationRouteDiscovery,
    INavigationViewItemFactory navigationViewItemFactory)
    : INavigationRegistry
{
    private readonly Lock _routesRegistrationLock = new();
    private bool _routesRegistered;

    public IReadOnlyList<object> CreateViewItems(NavMenuRegion region)
    {
        EnsureRoutesRegistered();

        var navigationItems = navigationRouteDiscovery.Discover(region);

        return navigationViewItemFactory.Create(navigationItems);
    }

    public void EnsureRoutesRegistered()
    {
        lock (_routesRegistrationLock)
        {
            if (_routesRegistered)
                return;
        }

        lock (_routesRegistrationLock)
        {
            if (_routesRegistered)
                return;

            RegisterRoutes(navigationRouteDiscovery.DiscoverAll());

            _routesRegistered = true;
        }
    }

    private void RegisterRoutes(IReadOnlyList<DiscoveredNavigationItem> navigationItems)
    {
        foreach (var item in navigationItems)
        {
            navigationService.RegisterRoute(
                item.Group,
                new RouteItem
                {
                    Group = item.Group,
                    Title = item.Title,
                    Description = item.Description,
                    Source = item.Source,
                    Order = item.Order
                });
        }
    }
}
