using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Zenergy.Core.Enums;

namespace Zenergy.Core.Presentation.Converters
{
    // 辅助转换器：编辑模式 → 按钮文本
    public class EditModeToButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not EditMode editMode) return "提交"; // 默认值

            return editMode switch
            {
                EditMode.Add => "新增",
                EditMode.Update => "保存",
                _ => "提交" // 兜底
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return DependencyProperty.UnsetValue;
        }
    }
}