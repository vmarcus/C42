// Конфигурация Serilog вынесена в код, используя Fluent API,
// чтобы не загромождать appsettings.json и оставить в нем только
// пользовательские настройки и общие настроки приложения
using System;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Events;
using Serilog.Exceptions;

namespace C42;

public static class LoggerConfiguration
{
    public static IServiceCollection AddConfiguredSerilog(this IServiceCollection services, string pathToLogFile)
    {
        services
            .AddSerilog((provider, loggerConfiguration) =>
            {
                // minimum levels
                loggerConfiguration
                    .ReadFrom.Services(provider)
                    .MinimumLevel.Information()
                    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", LogEventLevel.Information)
                    .MinimumLevel.Override("System", LogEventLevel.Warning)

                    // enrichers
                    .Enrich.FromLogContext()
                    .Enrich.WithExceptionDetails()
                    .Enrich.WithEnvironmentUserName()
                    .Enrich.WithMachineName()

                    // sinks
#if DEBUG
                    .WriteTo.Console()
                    .WriteTo.Debug()
#endif
                    .WriteTo.Async(a => a.File(
                        path: pathToLogFile,
                        fileSizeLimitBytes: 1_024_000,
                        rollOnFileSizeLimit: true,
                        shared: false,
                        buffered: true,
                        flushToDiskInterval: TimeSpan.FromSeconds(1),
                        outputTemplate:
                        "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
                    ));
            });

        return services;
    }
}
