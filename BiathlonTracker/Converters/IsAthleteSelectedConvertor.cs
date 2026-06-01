using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BiathlonTracker.Converters
{
    public class IsAthleteSelectedConvertor: IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value != null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
