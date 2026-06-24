using System.Collections.ObjectModel;
using System.Linq;
using C42.Navigation;
using CommunityToolkit.Mvvm.Collections;
using FluentAvalonia.UI.Controls;

namespace C42.Services;

public sealed class ShellNavigationItemsProvider(
    INavigationService navigationService,
    INavigationRegistry navigationRegistry)
    : IShellNavigationItemsProvider
{
    public ShellNavigationItems Create()
    {
        navigationRegistry.EnsureRoutesRegistered();

        var menuItems =
            new ObservableCollection<object>(navigationRegistry.CreateViewItems(NavMenuRegion.Main));

        var footerItems =
            new ObservableCollection<object>(navigationRegistry.CreateViewItems(NavMenuRegion.Footer)
            .OfType<FANavigationViewItem>());

        var groupedItems = new ObservableGroupedCollection<object, FANavigationViewItem>();

        foreach (var item in navigationService.GetRoutes())
        {
            groupedItems.AddGroup(item);
        }

        return new ShellNavigationItems(
            menuItems,
            footerItems,
            groupedItems);
    }
}
