using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.Toolbar;

public sealed class ToolbarRegionViewModel : ObservableObject, IToolbarRegion
{
    private readonly ObservableCollection<ToolbarItem> _items = [];
    public ReadOnlyObservableCollection<ToolbarItem> Items { get; }

    public ToolbarRegionViewModel()
    {
        Items = new ReadOnlyObservableCollection<ToolbarItem>(_items);
    }

    internal void Replace(IReadOnlyList<ToolbarItem> items)
    {
        _items.Clear();
        foreach (var item in items)
            _items.Add(item);
    }
}
