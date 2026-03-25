using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Zenergy.Core.Presentation.Converters
{
    public class DateTimeToTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                return $"{dateTime.Hour:D2}:{dateTime.Minute:D2}";
            }
            return "00:00";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string timeString && TimeSpan.TryParseExact(timeString, @"hh\:mm", culture, out var timeSpan))
            {
                if (parameter is DateTime originalDate)
                {
                    return originalDate.Date + timeSpan;
                }
                return DateTime.Today + timeSpan;
            }
            return value;
        }
    }
}