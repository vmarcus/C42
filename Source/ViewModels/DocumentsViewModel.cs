using System.Collections.Generic;
using Avalonia.Collections;
using C42.DataTable;
using C42.StateChannel;
using C42.StateKeys;
using C42.Toolbar;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace C42.ViewModels;

public partial class DocumentsViewModel(IToolbarHost toolbar, ISharedState sharedState)
    : ToolbarAwareViewModel(toolbar)
{
    partial void OnSelectedRowChanged(Dictionary<string, object>? value)
    {
        if (value is null) return;
        sharedState.Set(SharedStateKeys.SelectedDocument, value);
    }

    [ToolbarButton(ToolbarRegion.Main, nameof(OpenCommand), "\uE838", "Open something", 0)]
    [RelayCommand]
    private void Open()
    {
    }

    [ToolbarButton(ToolbarRegion.Main, nameof(CloseCommand), "\uE8BB", "Close something", 1)]
    [RelayCommand]
    private void Close()
    {
    }

    public AvaloniaDictionary<string, object> Options { get; set; } = new()
    {
        {"ScriptName", "DocumentsForLastMonth"},
        {"PageSize", 300}
    };

    [ObservableProperty]
    private GridState _state = new();

    [ObservableProperty]
    private Dictionary<string, object>? _selectedRow;
}
