using FluentIcons.Common;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Zenergy.Core.Presentation.Converters
{
    /// <summary>
    /// 字符串转Symbol枚举的转换器
    /// </summary>
    public class StringToSymbolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string iconStr)
            {
                if (Enum.TryParse<Symbol>(iconStr, true, out var symbol))
                    return symbol;
            }
            return Symbol.NavigationPerson; // 默认图标
        }

        // 反向转换（不需要则返回Unset）
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}