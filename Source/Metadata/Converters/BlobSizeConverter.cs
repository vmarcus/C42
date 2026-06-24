using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace C42.Metadata.Converters;

public sealed class BlobSizeConverter : IValueConverter
{
    public static readonly BlobSizeConverter Instance = new();

    private BlobSizeConverter() { }

    public object? Convert(object? value, Type targetType,
        object? parameter, CultureInfo culture)
    {
        if (value is null || value == DBNull.Value)
            return null;

        if (value is not byte[] bytes)
            return "[BLOB]";

        var length = bytes.Length;

        return length switch
        {
            < 1024 => $"[BLOB {length} B]",
            < 1024 * 1024 => $"[BLOB {length / 1024.0:F1} KB]",
            _ => $"[BLOB {length / 1024.0 / 1024.0:F1} MB]"
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
