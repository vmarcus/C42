using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.Toolbar;

public abstract partial class ToolbarItem(ToolbarRegion region, int priority = 0) : ObservableObject
{
    public ToolbarRegion Region { get; } = region;
    public int Priority { get; } = priority;
    [ObservableProperty] private bool _isVisible = true;
    [ObservableProperty] private bool _isEnabled = true;
}
