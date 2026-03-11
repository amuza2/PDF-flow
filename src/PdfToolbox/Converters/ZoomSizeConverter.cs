using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;

namespace PdfToolbox.Converters;

public class ZoomSizeConverter : IMultiValueConverter
{
    public static readonly ZoomSizeConverter Instance = new();

    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Count >= 2 && values[0] is double baseSize && values[1] is double zoomPercent)
        {
            return baseSize * (zoomPercent / 100.0);
        }
        return 196.0; // Default size
    }
}
