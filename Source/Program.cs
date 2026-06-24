using Avalonia;
using System;
using AsyncAwaitBestPractices;
using C42.Services;

namespace C42;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        using var single = new SingleInstanceService();

        if (!args.Contains("--fork") && !single.IsPrimaryInstance)
        {
            SingleInstanceService
                .SendToPrimaryAsync(new InstanceMessage("ACTIVATE", args))
                .SafeFireAndForget();

            return;
        }

        App.SingleInstance = single;

        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
