using BiathlonTracker.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BiathlonTracker.Converters
{
    public class TabEqualityConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return (ApplicationTab)value! == Enum.Parse<ApplicationTab>((string)parameter!);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
