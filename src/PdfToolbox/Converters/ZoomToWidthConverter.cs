using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace PdfToolbox.Converters;

public class ZoomToWidthConverter : IValueConverter
{
    public static readonly ZoomToWidthConverter Instance = new();
    
    private const double BaseWidth = 196.0;

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double zoomPercent)
        {
            return BaseWidth * (zoomPercent / 100.0);
        }
        return BaseWidth;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
