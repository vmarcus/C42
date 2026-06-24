using Avalonia.Media;

namespace C42.Services;

public interface IAccentColorService
{
    Color GetSystemAccentColor();

    void ApplyAccentColor(Color? color);

    void SaveAccentColor(Color color);

    Color ResetAccentColor();
}
