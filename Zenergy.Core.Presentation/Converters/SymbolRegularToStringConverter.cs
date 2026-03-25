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
    /// <summary>
    /// SymbolRegular 转字符串转换器
    /// </summary>
    public class SymbolRegularToStringConverter : IValueConverter
    {
        public static string ConvertToString(SymbolRegular symbol)
        {
            var symbolName = symbol.ToString();

            if (symbolName.Length > 2)
            {
                symbolName = symbolName[..^2];
            }

            symbolName = System.Text.RegularExpressions.Regex.Replace(
                symbolName,
                "([a-z])([A-Z])",
                "$1 $2"
            );

            return symbolName;
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is SymbolRegular symbol)
            {
                return ConvertToString(symbol);
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}