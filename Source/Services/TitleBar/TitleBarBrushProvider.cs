using Avalonia;
using Avalonia.Media;

namespace C42.Services;

public sealed class TitleBarBrushProvider : ITitleBarBrushProvider
{
    public Brush Create(bool isFork)
    {
        return new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0.5, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Colors.Transparent, 0.0),
                new GradientStop(Color.Parse(isFork ? "#80D791FC" : "#8091FC92"), 0.3),
                new GradientStop(Color.Parse(isFork ? "#FFAD5ED8" : "#FF5ED85F"), 0.6),
                new GradientStop(Colors.Transparent, 1.0)
            }
        };
    }
}

