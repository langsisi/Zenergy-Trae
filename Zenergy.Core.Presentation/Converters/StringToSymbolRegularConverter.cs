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
    /// 字符串转 SymbolRegular 转换器
    /// </summary>
    public class StringToSymbolRegularConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 这个方向（SymbolRegular 转字符串）不是主要功能，但可以保持一致性
            if (Enum.TryParse<SymbolRegular>(value.ToString(), out SymbolRegular symbol))
            {
                return symbol;
            }
            return SymbolRegular.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string text && !string.IsNullOrWhiteSpace(text))
            {
                try
                {
                    // 移除空格并添加后缀（通常是24，具体取决于您使用的版本）
                    var enumName = text.Replace(" ", "") + "24";

                    // 尝试解析枚举
                    if (Enum.TryParse<SymbolRegular>(enumName, out var symbol))
                    {
                        return symbol;
                    }

                    // 如果带数字后缀解析失败，尝试不带后缀
                    if (Enum.TryParse<SymbolRegular>(text.Replace(" ", ""), out var symbolWithoutSuffix))
                    {
                        return symbolWithoutSuffix;
                    }
                }
                catch
                {
                    // 解析失败，返回默认值
                }
            }

            // 返回默认图标或根据参数返回特定图标
            if (parameter is string defaultSymbol && Enum.TryParse<SymbolRegular>(defaultSymbol, out var defaultResult))
            {
                return defaultResult;
            }

            return SymbolRegular.Empty; // 或者您选择的默认图标
        }
    }
}