using System.Collections.Generic;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;

namespace C42.Navigation;

public interface INavigationService
{
    void Initialize(FANavigationView navigationView, FAFrame navigationFrame);
    void RegisterRoute(string route, RouteItem routeItem);
    Dictionary<string, List<RouteItem>> GetRoutes();
    void NavigateTo(string? route, FANavigationTransitionInfo transitionInfo, object? parameter = null);
    void GoBack();
    RouteItem? GetCurrentRoute();
}
