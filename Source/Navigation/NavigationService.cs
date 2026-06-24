using System.Collections.Generic;
using System.Linq;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;
using FluentAvalonia.UI.Navigation;

namespace C42.Navigation;

public class NavigationService : INavigationService
{
    private FANavigationView? _navigationView;
    private FAFrame? _navigationFrame;
    private Dictionary<string, List<RouteItem>> _routes = new();
    private RouteItem? _currentRoute;

    public void Initialize(FANavigationView navigationView, FAFrame navigationFrame)
    {
        _navigationView = navigationView;
        _navigationFrame = navigationFrame;

        _navigationView.ItemInvoked += OnItemInvoked;
        _navigationView.BackRequested += OnBackRequested;
        _navigationFrame.Navigating += OnNavigatingTo;
        _navigationFrame.Navigated += OnNavigatedFrom;
    }

    public void RegisterRoute(string route, RouteItem routeItem)
    {
        if (!_routes.TryGetValue(route, out var value))
        {
            value = [];
            _routes.Add(route, value);
        }

        value.Add(routeItem);
    }

    public Dictionary<string, List<RouteItem>> GetRoutes() => _routes;

    public void NavigateTo(string? route, FANavigationTransitionInfo transitionInfo, object? parameter = null)
    {
        if (string.IsNullOrEmpty(route)) return;

        var item = _routes
            .SelectMany(r => r.Value)
            .FirstOrDefault(i => i.Title == route);

        if (item != null)
            _navigationFrame?.Navigate(item.Source, parameter, transitionInfo);
    }

    public void GoBack() => _navigationFrame?.GoBack(new FASlideNavigationTransitionInfo());

    public RouteItem? GetCurrentRoute() => _currentRoute;

    private void OnItemInvoked(object? sender, FANavigationViewItemInvokedEventArgs e)
    {
        if (e.InvokedItemContainer != null && e.InvokedItemContainer.Tag == null) return;
        NavigateTo(e.InvokedItem.ToString(), e.RecommendedNavigationTransitionInfo);
    }

    private void OnBackRequested(object? sender, FANavigationViewBackRequestedEventArgs e) =>
        GoBack();

    private void OnNavigatingTo(object? sender, FANavigatingCancelEventArgs e)
    {
        if (_navigationFrame?.Content is INavigationAware view)
            view.OnNavigatingTo(e);
    }

    private void OnNavigatedFrom(object? sender, FANavigationEventArgs e)
    {
        if (e.Content is INavigationAware view)
            view.OnNavigatedFrom(e);

        _currentRoute = _routes.SelectMany(x => x.Value)
            .FirstOrDefault(r => r.Source == e.SourcePageType);
    }
}
