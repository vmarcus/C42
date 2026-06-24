using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Collections;
using FluentAvalonia.UI.Controls;

namespace C42.Services;

public sealed record ShellNavigationItems(
    ObservableCollection<object> MenuItems,
    ObservableCollection<object> FooterItems,
    ObservableGroupedCollection<object, FANavigationViewItem> GroupedItems
    );
