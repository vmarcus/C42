using Avalonia.Media;

namespace C42.Services;

public interface ITitleBarBrushProvider
{
    Brush Create(bool isFork);
}
