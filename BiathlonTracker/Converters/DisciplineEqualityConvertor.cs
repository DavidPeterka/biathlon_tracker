using BiathlonTracker.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace BiathlonTracker.Converters
{
    public class DisciplineEqualityConvertor : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return (Discipline)value! == Enum.Parse<Discipline>((string)parameter!);
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
