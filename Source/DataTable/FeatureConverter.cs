using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace C42.DataTable;

public class FeatureConverter : IValueConverter
{
    public static FeatureConverter Instance { get; } = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DataGridFeature features &&
            parameter is string name &&
            Enum.TryParse<DataGridFeature>(name, out var flag))
        {
            return (features & flag) != 0;
        }

        return false;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
