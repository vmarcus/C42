using System;
using Avalonia.Controls;
using C42.Navigation;
using C42.ViewModels;
using CommunityToolkit.Mvvm.DependencyInjection;
using FluentAvalonia.UI.Media.Animation;
using FluentAvalonia.UI.Navigation;

namespace C42.Views;

[NavigationItem(
    "(none)",
    "Home",
    "Home page",
    "Home",
    NavMenuRegion.None,
    0)]
public partial class HomeView : ViewBase<HomeViewModel>, INavigationAware
{
    private readonly INavigationService _navigationService;

    public HomeView()
    {
        InitializeComponent();
        _navigationService = Ioc.Default.GetRequiredService<INavigationService>();

        Unloaded += (_, e) =>
        {
            WaitRing.IsActive = false;
            OverlayHost.IsVisible = false;
        };
    }

    private void OnRouteSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.AddedItems.Count == 0)
            return;

        if (e.AddedItems[0] is not RouteItem routeItem || string.IsNullOrWhiteSpace(routeItem.Title))
            return;

        OverlayHost.IsVisible = true;
        WaitRing.IsActive = true;

        _navigationService.NavigateTo(routeItem.Title, new FAEntranceNavigationTransitionInfo());

        if (sender is ListBox listBox)
            listBox.SelectedItem = null;
    }

    public void OnNavigatingTo(FANavigatingCancelEventArgs args)
    {
    }

    public void OnNavigatedFrom(FANavigationEventArgs args)
    {
    }
}
