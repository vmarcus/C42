using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using AsyncAwaitBestPractices;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using C42.Options;
using CommunityToolkit.Mvvm.DependencyInjection;
using C42.Views;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Serilog;

namespace C42;

public partial class App
{
    public static string LocalSettingsFile { get; private set; } = "appsettings.json";
    public static string HomePath { get; private set; } = ".";
    public static string LogPath { get; private set; } = ".";
    public static string LogFile { get; private set; } = "_.log";

    private static IHost Bootstrap(IClassicDesktopStyleApplicationLifetime lifetime)
    {
        IHost appHost;

        SetupExceptionHandling();
        try
        {
            CheckRuntimeEnvironment();
            appHost = CreateHostBuilder(lifetime.Args ?? []);
            Ioc.Default.ConfigureServices(appHost.Services);
            CheckLocalConnectionSettings();
            appHost.StartAsync()
                .SafeFireAndForget(onException: ex => LogUnhandledException(ex, "AppHost"));
            ;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application host startup failed");
            LogUnhandledException(ex, "Host.Start");
            Log.CloseAndFlush();
            throw;
        }

        return appHost;
    }

    private static IHost CreateHostBuilder(string[] args)
    {
        var builder = Host.CreateApplicationBuilder();
        // Environment
        builder.Environment.ApplicationName = Assembly.GetExecutingAssembly().GetName().Name!;
        // Configuration
        builder.Configuration
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .SetBasePath(HomePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile(LocalSettingsFile, optional: true, reloadOnChange: true);
        // Configure used options
        var dataConnectionOptions = builder.Configuration.GetRequiredSection(nameof(DataConnection));
        var hostOptions = builder.Configuration.GetRequiredSection(nameof(Host));
        var localSettings = builder.Configuration.GetRequiredSection(nameof(LocalSettings));
        // Configure IOptions
        builder.Services
            .AddOptions()
            .Configure<HostOptions>(hostOptions)
            .Configure<DataConnection>(dataConnectionOptions)
            .ConfigureWritable<LocalSettings>(localSettings, LocalSettingsFile);
        // Logging
        builder.Logging.ClearProviders();
        builder.Services.AddConfiguredSerilog(LogFile);
        // Service container
        builder.Services.AddApplicationServices();

        return builder.Build();
    }

    private static void CheckLocalConnectionSettings()
    {
        var localOptions = Ioc.Default.GetRequiredService<IWritableOptions<LocalSettings>>();
        if (!string.IsNullOrEmpty(localOptions.Value.Connection.DataProvider)
            && !string.IsNullOrEmpty(localOptions.Value.Connection.ConnectionString))
            return;

        var dataConnections = Ioc.Default.GetRequiredService<IOptions<DataConnection>>().Value;
        if (dataConnections == null)
        {
            throw new ApplicationException("Data connection options are not configured.");
        }

        var connection = dataConnections.Connections.FirstOrDefault();
        if (connection == null)
        {
            throw new ApplicationException("No data connection configured.");
        }

        localOptions.Update(o => o.Connection = connection);
    }

    private static void CheckRuntimeEnvironment()
    {
        HomePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Assembly.GetExecutingAssembly().GetName().Name!);

        LogPath = Path.Combine(HomePath, "Logs");

        if (!Directory.Exists(HomePath))
            Directory.CreateDirectory(HomePath);

        var pathToSettings = Path.Combine(HomePath, LocalSettingsFile);
        if (!File.Exists(pathToSettings))
        {
            var localSettings = new LocalSettingsRoot();
            File.WriteAllText(pathToSettings, JsonSerializer.Serialize(localSettings, new JsonSerializerOptions
            {
                WriteIndented = true
            }));
        }

        if (!Directory.Exists(LogPath))
            Directory.CreateDirectory(LogPath);

        LogFile = Path.Combine(LogPath, $"{Assembly.GetExecutingAssembly().GetName().Name!}.log");
        LocalSettingsFile = pathToSettings;
    }

    private static void SetupExceptionHandling()
    {
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            LogUnhandledException((Exception)e.ExceptionObject, "AppDomain.CurrentDomain.UnhandledException");

        Dispatcher.UIThread.UnhandledException += (s, e) =>
        {
            LogUnhandledException(e.Exception, "Dispatcher.UIThread.UnhandledException");
            e.Handled = true;
        };
    }

    public static void LogUnhandledException(Exception exception, string source)
    {
        var logger = Ioc.Default.GetRequiredService<ILogger<App>>();
        var message = $"Unhandled exception ({source})";

        try
        {
            var assemblyName = Assembly.GetExecutingAssembly().GetName();
            message = string.Format($"Unhandled exception in {assemblyName.Name} v{assemblyName.Version}");
        }
        catch (Exception ex)
        {
            logger?.LogError(ex, "Exception in LogUnhandledException");
        }
        finally
        {
            logger?.LogError(exception, message);
            var mainWindow = Window as MainWindow;
            mainWindow?.ShowErrorDialogAsync(message, exception.ToString()).SafeFireAndForget();
        }
    }
}