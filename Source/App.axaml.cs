using System;
using System.CommandLine;
using System.Reflection;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Threading;
using C42.Services;
using C42.Views;
using CommunityToolkit.Mvvm.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

namespace C42;

public partial class App : Application
{
    public static SingleInstanceService SingleInstance { get; set; } = null!;
    public static IHost AppHost { get; private set; } = null!;
    public static TopLevel Window { get; private set; } = null!;
    public static string SystemIconFont { get; private set; } = "Segoe MDL2 Assets";
    public static bool IsFork { get; private set; }
    public static string? StartPage { get; private set; }
    public static bool RunMinimized { get; set; }

    public override void Initialize()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.Args != null) ParseCommandLine(desktop.Args);

            if (Environment.OSVersion.Version.Build >= 22000)
                SystemIconFont = "Segoe Fluent Icons";

            AppHost = Bootstrap(desktop);
            var logger = Ioc.Default.GetRequiredService<ILogger<App>>();
            logger.LogInformation("Application started");
        }

        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            Current!.Resources["SymbolThemeFontFamily"] = new FontFamily(SystemIconFont);

            desktop.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            desktop.MainWindow = new MainWindow();
            Window = desktop.MainWindow;
            desktop.Exit += OnExit;

            SingleInstance.MessageReceived += message =>
            {
                Dispatcher.UIThread.Post(() =>
                {
                    HandleInstanceMessage(desktop.MainWindow, message);
                });
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void HandleInstanceMessage(Window window, InstanceMessage message)
    {
        switch (message.Command)
        {
            case "ACTIVATE":
                if (!window.IsVisible)
                    window.Show();

                if (window.WindowState == WindowState.Minimized)
                    window.WindowState = WindowState.Normal;

                window.Activate();
                break;
        }
    }

    private static void OnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        var logger = Ioc.Default.GetRequiredService<ILogger<App>>();
        var lifetime = Ioc.Default.GetRequiredService<IHostApplicationLifetime>();
        lifetime.StopApplication();
        logger.LogInformation("Application stopped");
        Log.CloseAndFlush();
    }

    private static void ParseCommandLine(string[] args)
    {
        RootCommand rootCommand = new($"{Assembly.GetExecutingAssembly().GetName().Name!}");

        Option<bool> forkOption = new ("--fork");
        Option<string> pageOption = new ("--page");
        Option<bool> runMinimizedOption = new ("--run-minimized");

        rootCommand.Add(forkOption);
        rootCommand.Add(pageOption);
        rootCommand.Add(runMinimizedOption);
        var parseResult = rootCommand.Parse(args);

        IsFork = parseResult.GetValue(forkOption);
        StartPage = parseResult.GetValue(pageOption);
        RunMinimized = parseResult.GetValue(runMinimizedOption);
    }
}
