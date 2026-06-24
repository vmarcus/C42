using System;
using System.Collections.Generic;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.Collections;
using CommunityToolkit.Mvvm.ComponentModel;

namespace C42.Filters;

public partial class FilterContext : ObservableObject
{
    public string? Where;
    public AvaloniaDictionary<string, object> Parameters { get; set; } = [];
    public event Action? FiltersContextChanged;
    public void RaiseChanged() => FiltersContextChanged?.Invoke();
}
