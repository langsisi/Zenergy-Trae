using FluentIcons.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using Wpf.Ui.Controls;

namespace Zenergy.Core.Presentation.Converters
{
    public class SymbolIconConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Symbol symbol)
            {
                return symbol;
            }

            if (value is int intValue)
            {
                return (Symbol)intValue;
            }

            if (value is string stringValue)
            {
                // 尝试从字符串解析Symbol
                if (Enum.TryParse<Symbol>(stringValue, out Symbol result))
                {
                    return result;
                }
            }

            return Symbol.AccessTime;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}