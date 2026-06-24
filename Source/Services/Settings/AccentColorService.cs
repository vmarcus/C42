using System;
using Avalonia;
using Avalonia.Media;
using C42.Options;
using FluentAvalonia.Styling;

namespace C42.Services;

public sealed class AccentColorService(IWritableOptions<LocalSettings> localSettings) : IAccentColorService
{
    private readonly FluentAvaloniaTheme? _faTheme = Application.Current!.Styles[0] as FluentAvaloniaTheme;

    public Color GetSystemAccentColor()
    {
        if (_faTheme?.TryGetResource("SystemAccentColor", null, out var currentColor) == true)
            return (Color)currentColor;

        throw new InvalidOperationException("Unable to retrieve SystemAccentColor");
    }

    public void ApplyAccentColor(Color? color)
    {
        if (_faTheme is null)
            throw new InvalidOperationException("FluentAvaloniaTheme is not available");

        _faTheme.CustomAccentColor = color;
    }

    public void SaveAccentColor(Color color)
    {
        localSettings.Update(s => s.Appearance.AccentColor = color.ToString());
    }

    public Color ResetAccentColor()
    {
        ApplyAccentColor(null);

        var systemAccentColor = GetSystemAccentColor();

        SaveAccentColor(systemAccentColor);

        return systemAccentColor;
    }
}
