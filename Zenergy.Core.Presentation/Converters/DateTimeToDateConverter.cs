using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Zenergy.Core.Presentation.Converters
{
    //转换器类
    public class DateTimeToDateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                return dateTime.Date;
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime selectedDate)
            {
                if (parameter is DateTime originalTime)
                {
                    return selectedDate.Date + originalTime.TimeOfDay;
                }
                return selectedDate.Date;
            }
            return null;
        }
    }
}