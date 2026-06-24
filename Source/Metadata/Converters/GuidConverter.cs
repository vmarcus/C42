using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace C42.Metadata.Converters;

public sealed class GuidConverter : IValueConverter
{
    public static readonly GuidConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is not Guid s ? value : s.ToString().ToUpperInvariant();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is not string s ? value : Guid.TryParse(s, out var g) ? g : value;
    }
}
