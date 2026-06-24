using System;
using Avalonia.Styling;
using FluentAvalonia.Styling;

namespace C42.Helpers;

public static class Theme
{
    public static ThemeVariant GetThemeVariant(string? value)
    {
        return value switch
        {
            FluentAvaloniaTheme.LightModeString => ThemeVariant.Light,
            FluentAvaloniaTheme.DarkModeString => ThemeVariant.Dark,
            "Default" => ThemeVariant.Default,
            _ => throw new ArgumentException($"Invalid theme variant: {value}"),
        };
    }
}
