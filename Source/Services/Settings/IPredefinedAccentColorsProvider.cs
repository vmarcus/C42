using System.Collections.Generic;
using Avalonia.Media;

namespace C42.Services;

public interface IPredefinedAccentColorsProvider
{
    IReadOnlyList<Color> GetColors();
}
