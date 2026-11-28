using System;
using System.Reflection;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using C42.Options;
using C42.ViewModels;
using C42.Services;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Input;
using FluentAvalonia.Styling;
using FluentAvalonia.UI.Controls;
using FluentAvalonia.UI.Windowing;

namespace C42.Views;

public partial class MainWindow : FAAppWindow
{
    private MainWindowViewModel? ViewModel { get; set; }
    private readonly IWritableOptions<LocalSettings> _options;
    private readonly IApplicationThemeService _themeService;
    private Appearance _appearance;

    public MainWindow()
    {
        _options = Ioc.Default.GetRequiredService<IWritableOptions<LocalSettings>>();
        _themeService = Ioc.Default.GetRequiredService<IApplicationThemeService>();

        _appearance = _options.Value.Appearance;

        ViewModel = Ioc.Default.GetRequiredService<MainWindowViewModel>();
        DataContext = ViewModel;

        ExtendClientAreaToDecorationsHint = true;
        TitleBar.ExtendsContentIntoTitleBar = true;

        InitializeComponent();

        if (!App.IsFork) SetTrayIcon();
    }


    protected override void OnOpened(EventArgs e)
    {
        if (App.RunMinimized)
        {
            Hide();
            App.RunMinimized = false;
        }

        base.OnOpened(e);

        if (App.IsFork && _appearance.WindowState == WindowState.Normal)
            Position = new PixelPoint(_appearance.WindowPositionLeft + 50, _appearance.WindowPositionTop + 50);
        else
            Position = new PixelPoint(_appearance.WindowPositionLeft, _appearance.WindowPositionTop);
        Width = _appearance.WindowWidth;
        Height = _appearance.WindowHeight;
        WindowState = _appearance.WindowState;

        _themeService.UpdateTheme();

        var thm = ActualThemeVariant;
        if (IsWindows11 && thm != FluentAvaloniaTheme.HighContrastTheme)
        {
            Dispatcher.UIThread.Post(_themeService.TryEnableMicaEffect);
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        if (App.IsFork && Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.Shutdown();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        // reread appearance settings
        _appearance = _options.Value.Appearance;

        _appearance.WindowPositionLeft = Position.X;
        _appearance.WindowPositionTop = Position.Y;
        _appearance.WindowWidth = Width;
        _appearance.WindowHeight = Height;
        _appearance.WindowState = WindowState;
        _options.Update(opt => opt.Appearance = _appearance);

        if (!App.IsFork)
        {
            e.Cancel = true;
            Hide();
        }

        base.OnClosing(e);
    }

    public async Task ShowErrorDialogAsync(string? header, string? content)
    {
        await Dispatcher.UIThread.InvokeAsync(async () =>
        {
            var td = new FATaskDialog
            {
                Title = Assembly.GetExecutingAssembly().GetName().Name,
                Header = header,
                Content = content ?? string.Empty,
                Buttons = { FATaskDialogButton.OKButton },
                XamlRoot = this
            };
            await td.ShowAsync();
        });
    }

    private void SetTrayIcon()
    {
        var appName = Assembly.GetExecutingAssembly().GetName().Name;
        var icons = new TrayIcons
        {
            new TrayIcon
            {
                Icon = new WindowIcon(
                    new Bitmap(AssetLoader.Open(new Uri($"avares://{appName}/Assets/avalonia-logo.ico")))),
                Command = new RelayCommand(MainWindowViewModel.ShowWindow),
                Menu =
                [
                    new NativeMenuItem("Settings")
                    {
                        Command = new RelayCommand(ViewModel!.ShowSettings),
                    },
                    new NativeMenuItem("Exit")
                    {
                        Command = new RelayCommand(MainWindowViewModel.ExitApplication),
                    },
                ]
            }
        };

        TrayIcon.SetIcons(Application.Current!, icons);
        // TrayIcon.SetIcons(Application.Current, null); // remove tray icon
    }
}
