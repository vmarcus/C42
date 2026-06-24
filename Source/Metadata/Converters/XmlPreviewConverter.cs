using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace C42.Metadata.Converters;

public class XmlPreviewConverter(int length) : IValueConverter
{
    public object? Convert(object? value, Type targetType,
        object? parameter, CultureInfo culture)
    {
        if (value is not string text)
            return value;

        return text.Length <= length
            ? text
            : string.Concat(text.AsSpan(0, length), "...");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
