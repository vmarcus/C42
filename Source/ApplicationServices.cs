using C42.DataService;
using C42.DataTable;
using C42.Filters;
using C42.Metadata;
using C42.Metadata.Rules;
using C42.Metadata.Schema;
using C42.Navigation;
using C42.Services;
using C42.StateChannel;
using C42.Toolbar;
using C42.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace C42;

public static class ApplicationServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services
            .AddSingleton<IDataProvider, DataProvider>()
            .AddSingleton<ISchemaCache, SchemaCache>()
            .AddSingleton<ISharedState, SharedState>()
            // DataGrid
            // Columns factory
            .AddSingleton<DataGridColumnFactory>()
            // and rules
            .AddSingleton<IMetadataColumnRule, BoolMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, DateTimeMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, NumericMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, IntegerMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, XmlMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, BlobMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, JsonMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, GuidMetadataColumnRule>()
            .AddSingleton<IMetadataColumnRule, DefaultTextMetadataColumnRule>() // must be last
            // Filters
            .AddSingleton<IFilterControlFactory, StringFilterFactory>()
            .AddSingleton<IFilterControlFactory, IntegerFilterFactory>()
            .AddSingleton<IFilterControlFactory, NumericFilterFactory>()
            .AddSingleton<IFilterControlFactory, DataFilterFactory>()
            .AddSingleton<IFilterControlFactory, GuidFilterFactory>()
            .AddSingleton<IFilterControlFactory, BoolFilterFactory>()
            .AddSingleton<IDependentFilterService, DependentFilterService>()
            // Navigation
            .AddSingleton<INavigationService, NavigationService>()
            .AddSingleton<INavigationRouteDiscovery, NavigationRouteDiscovery>()
            .AddSingleton<INavigationViewItemFactory, NavigationViewItemFactory>()
            .AddSingleton<INavigationRegistry, NavigationRegistry>()
            .AddSingleton<IToolbarHost, ToolbarHost>()
            // Shell services
            .AddSingleton<ServerSelectionProvider>()
            .AddSingleton<IShellNavigationItemsProvider, ShellNavigationItemsProvider>()
            .AddSingleton<IForkService, ForkService>()
            .AddSingleton<ITitleBarBrushProvider, TitleBarBrushProvider>()
            .AddSingleton<IAccentColorService, AccentColorService>()
            .AddSingleton<IPredefinedAccentColorsProvider, PredefinedAccentColorsProvider>()
            .AddSingleton<IPreviewDataProvider, PreviewDataProvider>()
            // ViewModels
            .AddSingleton<MainWindowViewModel>()
            .AddSingleton<ShellViewModel>()
            .AddTransient<HomeViewModel>()
            .AddTransient<DocumentsViewModel>()
            .AddTransient<InitialPackagesViewModel>()
            .AddTransient<SettingsViewModel>()
            .AddTransient<AccentColorViewModel>();

        return services;
    }
}
