using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace PdfToolbox.Converters;

public class ZoomPercentToScaleConverter : IValueConverter
{
    public static readonly ZoomPercentToScaleConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double zoomPercent)
        {
            return zoomPercent / 100.0;
        }
        return 1.0;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double scale)
        {
            return scale * 100.0;
        }
        return 100.0;
    }
}
