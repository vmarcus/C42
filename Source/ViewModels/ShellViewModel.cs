using System.Collections.ObjectModel;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media;
using C42.Navigation;
using C42.Services;
using C42.StateChannel;
using C42.StateKeys;
using C42.Toolbar;
using CommunityToolkit.Mvvm.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Media.Animation;

namespace C42.ViewModels;

public sealed partial class ShellViewModel : ToolbarAwareViewModel
{
    private readonly INavigationService _navigationService;
    private readonly IForkService _forkService;
    private readonly ServerSelectionProvider _serverSelectionProvider;
    private readonly ISharedState _sharedState;
    private ToolbarButtonItem? _goHomeButton;
    private ToolbarButtonItem? _launchForkButton;
    private ToolbarComboBoxItem? _serversComboBoxItem;

    public ShellViewModel(
        INavigationService navigationService,
        IForkService forkService,
        ITitleBarBrushProvider titleBarBrushProvider,
        IShellNavigationItemsProvider shellNavigationItemsProvider,
        ISharedState sharedState,
        ServerSelectionProvider serverSelectionProvider,
        IToolbarHost toolbar)
        : base(toolbar)
    {
        _navigationService = navigationService;
        _forkService = forkService;
        _serverSelectionProvider = serverSelectionProvider;
        _sharedState = sharedState;

        var navigationItems = shellNavigationItemsProvider.Create();
        NavigationViewMenuItems = navigationItems.MenuItems;
        NavigationViewFooterItems = navigationItems.FooterItems;
        NavigationViewGroupedItems = navigationItems.GroupedItems;

        TitleBarColor = titleBarBrushProvider.Create(App.IsFork);

        IsActive = true;
    }

    public override async Task OnViewActivated(CancellationToken viewCts = default)
    {
        await base.OnViewActivated(viewCts);

        Toolbar.SetShared(GetToolbarContext());

        _ = _sharedState.Subscribe(SharedStateKeys.HomeButtonEnabled,
            (value) => { _goHomeButton?.IsEnabled = value; }, invokeImmediately: true);
        _ = _sharedState.Subscribe(SharedStateKeys.NavigationViewItem,
            (n) => { SelectedNavigationItem = n; }, invokeImmediately: true);
    }

    private ToolbarContext GetToolbarContext()
    {
        _goHomeButton = new ToolbarButtonItem(
            region: ToolbarRegion.Navigation,
            text: "Home",
            command: GoHomeCommand,
            priority: 0,
            icon: "\uE80F",
            tooltip: "Экран навигации");

        _serversComboBoxItem = new ToolbarComboBoxItem(
            region: ToolbarRegion.Navigation,
            priority: 1,
            tooltip: "Выбор сервера",
            itemsSource: _serverSelectionProvider.Servers,
            selectedItem: _serverSelectionProvider.SelectedServer,
            selectedIndex: _serverSelectionProvider.SelectedServerIndex,
            sharedStateKey: SharedStateKeys.SelectedServerName);

        _launchForkButton = new ToolbarButtonItem(
            region: ToolbarRegion.Status,
            text: "Fork",
            command: LaunchForkCommand,
            priority: 100,
            icon: "\uE72D",
            tooltip: $"Новый экземпляр {Assembly.GetExecutingAssembly().GetName().Name!}")
        {
            IsVisible = !App.IsFork
        };

        return new ToolbarContext(
        [
            _goHomeButton,
            _serversComboBoxItem,
            _launchForkButton
        ]);
    }

    [RelayCommand]
    private void GoHome()
    {
        _navigationService.NavigateTo("Home", new FAEntranceNavigationTransitionInfo());
    }

    [RelayCommand]
    private void LaunchFork()
    {
        var route = _navigationService.GetCurrentRoute();
        _forkService.StartFork(route?.Title ?? "Home");
    }

    [ObservableProperty] private FANavigationViewItem? _selectedNavigationItem;
    [ObservableProperty] private bool _isHomeButtonActive;
    [ObservableProperty] private Brush _titleBarColor;

    public ObservableCollection<object> NavigationViewMenuItems { get; private set; }
    public ObservableCollection<object> NavigationViewFooterItems { get; private set; }
    public ObservableGroupedCollection<object, FANavigationViewItem> NavigationViewGroupedItems { get; private set; }
}
