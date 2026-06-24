using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Xaml.Interactivity;

namespace C42.DataTable;

using Avalonia;

public static class GridFeatures
{
    public static readonly AttachedProperty<DataGridFeature> FeaturesProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, DataGridFeature>(
            "Features", typeof(GridFeatures), DataGridFeature.None);

    public static readonly AttachedProperty<IDictionary<string, object>?> OptionsProperty =
        AvaloniaProperty.RegisterAttached<DataGrid, IDictionary<string, object>?>(
            "Options", typeof(GridFeatures));

    public static void SetFeatures(AvaloniaObject element, DataGridFeature value)
        => element.SetValue(FeaturesProperty, value);

    public static DataGridFeature GetFeatures(AvaloniaObject element)
        => element.GetValue(FeaturesProperty);

    public static IDictionary<string, object>? GetOptions(AvaloniaObject element)
        => element.GetValue(OptionsProperty);

    public static bool HasFeature(DataGrid grid, DataGridFeature feature)
        => (GetFeatures(grid) & feature) != 0;

    static GridFeatures()
    {
        FeaturesProperty.Changed.AddClassHandler<DataGrid>(OnFeaturesChanged);
        OptionsProperty.Changed.AddClassHandler<DataGrid>(OnOptionsChanged);
    }

    private static void OnFeaturesChanged(DataGrid grid, AvaloniaPropertyChangedEventArgs e)
    {
        // по дефолту отключаем все возможности
        // в подключаемых Behaviors эти опции будут включены
        grid.CanUserReorderColumns = false;
        grid.CanUserResizeColumns = false;
        grid.CanUserSortColumns = false;

        var features = (DataGridFeature)e.NewValue!;
        AttachBehaviors(grid, features);
        UpdateFeatureState(grid, features);
    }

    private static void AttachBehaviors(DataGrid grid, DataGridFeature features)
    {
        foreach (var feature in Enum.GetValues<DataGridFeature>())
        {
            if (!features.HasFlag(feature))
                continue;

            var types = FeatureRegistry.Get(feature);
            if (types == null) continue;

            foreach (var type in types)
            {
                var behavior = (Behavior)Activator.CreateInstance(type)!;
                Interaction.GetBehaviors(grid).Add(behavior);
            }
        }
    }

    private static void UpdateFeatureState(DataGrid grid, DataGridFeature features)
    {
        foreach (var behavior in Interaction.GetBehaviors(grid))
        {
            if (behavior is not IFeatureBehavior featureBehavior)
                continue;
            var enabled = features.HasFlag(featureBehavior.Feature);

            if (enabled)
                featureBehavior.Enable();
            else
                featureBehavior.Disable();
        }
    }

    private static void OnOptionsChanged(DataGrid grid, AvaloniaPropertyChangedEventArgs e)
    {
        var behaviors = Interaction.GetBehaviors(grid);

        foreach (var behavior in behaviors.Cast<Behavior?>())
        {
            if (behavior != null) BindFeatureParameters(grid, behavior);
        }
    }

    private static void BindFeatureParameters(DataGrid grid, Behavior behavior)
    {
        if (behavior is IFeatureOptionsAware aware)
        {
            aware.OnFeatureOptionsChanged(grid);
        }
    }
}

internal static class FeatureRegistry
{
    private static readonly Dictionary<DataGridFeature, List<Type>> Features = new();

    static FeatureRegistry()
    {
        var types = typeof(FeatureBehavior<>).Assembly.GetTypes();

        foreach (var type in types)
        {
            if (type.IsAbstract)
                continue;

            if (!typeof(Behavior).IsAssignableFrom(type))
                continue;

            if (!typeof(IFeatureBehavior).IsAssignableFrom(type))
                continue;

            if (!IsFeatureBehavior(type))
                continue;

            var instance = (IFeatureBehavior)Activator.CreateInstance(type)!;

            if (!Features.TryGetValue(instance.Feature, out var list))
            {
                list = [];
                Features[instance.Feature] = list;
            }

            list.Add(type);
        }
    }

    private static bool IsFeatureBehavior(Type? t)
    {
        while (t != null)
        {
            if (t.IsGenericType &&
                t.GetGenericTypeDefinition() == typeof(FeatureBehavior<>))
                return true;

            t = t.BaseType!;
        }

        return false;
    }

    public static IReadOnlyList<Type>? Get(DataGridFeature feature)
    {
        return Features.TryGetValue(feature, out var list) ? list : null;
    }
}
