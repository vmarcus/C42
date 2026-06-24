namespace C42.DataTable;

public readonly struct FeatureOptionKey<T>(string name)
{
    public string Name { get; } = name;
}

public static class FeatureOptionKeys
{
    public static readonly FeatureOptionKey<string> ScriptName = new("ScriptName");
    public static readonly FeatureOptionKey<int> PageSize = new("PageSize");
    public static readonly FeatureOptionKey<int> SearchDelay = new("SearchDelay");
    public static readonly FeatureOptionKey<int> FilterDebounce = new("FilterDebounce");
    public static readonly FeatureOptionKey<bool> ServerFiltering = new("ServerFiltering");
}
