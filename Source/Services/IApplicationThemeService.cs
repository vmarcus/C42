using Avalonia.Media;

namespace C42.Services;

public interface IApplicationThemeService
{
    void UpdateTheme();
    void TryEnableMicaEffect();

    Color GetSystemAccentColor();

    void ApplyAccentColor(Color? color);

    void SaveAccentColor(Color? color);

    Color ResetAccentColor();
}
