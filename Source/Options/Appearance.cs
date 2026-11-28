using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;

namespace C42.Options;

[Serializable]
public class Appearance
{
    public int WindowPositionLeft { get; set; } = 200;
    public int WindowPositionTop { get; set; } = 200;
    public double WindowWidth { get; set; } = 1200;
    public double WindowHeight { get; set; } = 800;
    public WindowState WindowState { get; set; } = WindowState.Normal;
    public string? Theme { get; set; } = "Default";
    public Dictionary<string, string?> AccentColor { get; set; } = new() {{ "Default", "#FF0078D7" }};
    public Dictionary<string, List<GridColumn>> GridColumns { get; set; } = [];
}

public record GridColumn(string Name, double? Width);
