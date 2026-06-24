using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace C42.Metadata.Converters;

public class JsonPreviewConverter(int maxLength) : IValueConverter
{
    public object? Convert(object? value, Type targetType,
        object? parameter, CultureInfo culture)
    {
        if (value is not string json)
            return value;

        var compact = json.Replace("\r", "")
            .Replace("\n", "")
            .Trim();

        return compact.Length > maxLength
            ? string.Concat(compact.AsSpan(0, maxLength), "...")
            : compact;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
