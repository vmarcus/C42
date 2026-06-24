using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Interactivity;
using C42.Navigation;
using C42.StateChannel;
using C42.StateKeys;
using C42.ViewModels;
using CommunityToolkit.Mvvm.DependencyInjection;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;
using FluentAvalonia.UI.Navigation;

namespace C42.Views;

public partial class ShellView : ViewBase<ShellViewModel>
{
    private readonly INavigationService _navigationService;
    private readonly ISharedState _sharedState;

    public ShellView()
    {
        InitializeComponent();

        _sharedState = Ioc.Default.GetRequiredService<ISharedState>();
        _navigationService = Ioc.Default.GetRequiredService<INavigationService>();
        _navigationService.Initialize(NavView, NavFrame);

        NavFrame.Navigating += OnNavigatingTo;
        NavFrame.Navigated += OnNavigatedFrom;
        Loaded += OnLoaded;
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is ShellViewModel vm)
        {
            Attach(vm);
        }
    }

    private void Attach(ShellViewModel vm)
    {
        // Здесь НЕ создаём Toolbar.
        // ToolbarHost уже создан через DI.
        //
        // Здесь только View-specific wiring,
        // если понадобится.
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        _navigationService.NavigateTo(
            string.IsNullOrEmpty(App.StartPage) ? "Home" : App.StartPage,
            new FAEntranceNavigationTransitionInfo()
        );
    }

    private void OnNavigatingTo(object? sender, FANavigatingCancelEventArgs e)
    {
        _sharedState.Set(SharedStateKeys.HomeButtonEnabled, e.SourcePageType != typeof(HomeView));
    }

    private void OnNavigatedFrom(object? sender, FANavigationEventArgs e)
    {
        MoveSelectionInNavigationView(e.SourcePageType);
    }

    private void MoveSelectionInNavigationView(Type pageType)
    {
        var naviPoints = new List<object>();
        naviPoints.AddRange((IEnumerable<object>)NavView.MenuItemsSource);
        naviPoints.AddRange((IEnumerable<object>)NavView.FooterMenuItemsSource);
        naviPoints.Add(NavView.SettingsItem);

        foreach (var item in naviPoints.OfType<FANavigationViewItem>())
        {
            if (item.Tag is not Type tag || tag != pageType)
                continue;

            NavView.SelectedItem = item;
            _sharedState.Set(SharedStateKeys.NavigationViewItem, item);
            return;
        }

        NavView.SelectedItem = null;
        _sharedState.Set(SharedStateKeys.NavigationViewItem, null);
    }
}
