using System.Collections.ObjectModel;
using C42.StateChannel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.DependencyInjection;

namespace C42.Toolbar;

public sealed partial class ToolbarComboBoxItem : ToolbarItem
{
    private readonly ISharedState _sharedState;
    private readonly SharedStateKey<string?> _sharedStateKey;

    public ToolbarComboBoxItem(
        ToolbarRegion region,
        int priority = 0,
        string? tooltip = null,
        ObservableCollection<string>? itemsSource = null,
        string? selectedItem = null,
        int selectedIndex = -1,
        SharedStateKey<string?> sharedStateKey = default)
        : base(region, priority)
    {
        _sharedState = Ioc.Default.GetRequiredService<ISharedState>();
        _sharedStateKey = sharedStateKey;

        ItemsSource = itemsSource;
        SelectedItem = selectedItem;
        SelectedIndex = selectedIndex;
        Tooltip = tooltip;
    }

    partial void OnSelectedItemChanged(string? value)
    {
        _sharedState.Set(_sharedStateKey, value);
    }

    public ObservableCollection<string>? ItemsSource { get; }
    [ObservableProperty] private string? _selectedItem;
    [ObservableProperty] private int _selectedIndex;
    public string? Tooltip { get; }
}
