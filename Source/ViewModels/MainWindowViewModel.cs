using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using C42.Navigation;
using C42.Views;
using CommunityToolkit.Mvvm.Input;
using FluentAvalonia.UI.Media.Animation;

namespace C42.ViewModels;

public partial class MainWindowViewModel(INavigationService navigationService) : ViewModelBase
{
    [RelayCommand]
    public static void ShowWindow()
    {
        if (App.Window is not MainWindow window) return;
        if (window.IsVisible) return;
        window.Show();
        window.Activate();
    }

    [RelayCommand]
    public static void ExitApplication()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }

    [RelayCommand]
    public void ShowSettings()
    {
        if (App.Window is not MainWindow window) return;
        if (!window.IsVisible) window.Show();
        navigationService.NavigateTo("Настройки", new FAEntranceNavigationTransitionInfo());
    }
}
