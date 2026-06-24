using Avalonia.Controls;

namespace C42.DataTable;

public static class GridFeaturesExtensions
{
    public static void SetOption<T>(this DataGrid grid, FeatureOptionKey<T> key, T value)
    {
        var options = GridFeatures.GetOptions(grid);
        if (options == null || value == null)
            return;

        options[key.Name] = value;
    }

    public static T GetOption<T>(this DataGrid grid, FeatureOptionKey<T> key, T defaultValue = default!)
    {
        var options = GridFeatures.GetOptions(grid);
        if (options == null || !options.TryGetValue(key.Name, out var value))
            return defaultValue;

        return value is T t ? t : defaultValue;
    }
}
