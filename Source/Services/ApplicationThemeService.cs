using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Threading;
using C42.Options;
using FluentAvalonia.Styling;
using FluentAvalonia.UI.Windowing;

namespace C42.Services;

public sealed class ApplicationThemeService(IWritableOptions<LocalSettings> localSettings) : IApplicationThemeService
{
    private readonly FluentAvaloniaTheme? _faTheme = Application.Current!.Styles[0] as FluentAvaloniaTheme;
    private readonly IWritableOptions<LocalSettings> _localSettings = localSettings;

    public void UpdateTheme()
    {
        var faTheme = Application.Current!.Styles[0] as FluentAvaloniaTheme;
        var theme = localSettings.Value.Appearance.Theme;
        if (string.IsNullOrEmpty(theme)) theme = "Default";
        // set theme
        Application.Current.RequestedThemeVariant = Helpers.Theme.GetThemeVariant(theme);
        // set accent color
        if (localSettings.Value.Appearance.AccentColor.TryGetValue(theme, out var colorString)
            && Color.TryParse(colorString, out var color))
        {
            faTheme!.CustomAccentColor = color;
        }

        TryEnableMicaEffect();

        Application.Current.ActualThemeVariantChanged -= OnActualThemeVariantChanged;
        Application.Current.ActualThemeVariantChanged += OnActualThemeVariantChanged;
    }

    private void OnActualThemeVariantChanged(object? sender, EventArgs e)
    {
        TryEnableMicaEffect();
    }

    public void TryEnableMicaEffect()
    {
        // Windows 11?
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000)) return;

        var window = App.Window as FAAppWindow;

        if (App.Window.ActualThemeVariant != FluentAvaloniaTheme.HighContrastTheme)
        {
            Dispatcher.UIThread.Post(() =>
            {
                window?.Background = Brushes.Transparent;
                window?.TransparencyLevelHint = [WindowTransparencyLevel.Mica];
            });
        }
        else
        {
            window?.ClearValue(TemplatedControl.BackgroundProperty);
            window?.ClearValue(TopLevel.TransparencyBackgroundFallbackProperty);
        }
    }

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

    public void SaveAccentColor(Color? color)
    {
        var theme = _localSettings.Value.Appearance.Theme;
        if (theme is not null && color is not null)
            _localSettings.Update(s => s.Appearance.AccentColor[theme] = color.ToString());
    }

    public Color ResetAccentColor()
    {
        ApplyAccentColor(null);

        var systemAccentColor = GetSystemAccentColor();

        SaveAccentColor(systemAccentColor);

        return systemAccentColor;
    }
}
