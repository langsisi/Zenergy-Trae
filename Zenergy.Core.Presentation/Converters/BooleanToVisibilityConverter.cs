using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Zenergy.Core.Presentation.Converters
{
    [ValueConversion(typeof(bool), typeof(Visibility))]
    public class BooleanToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// 当为 true 时返回的 Visibility 值，默认为 Visible
        /// </summary>
        public Visibility TrueValue { get; set; } = Visibility.Visible;

        /// <summary>
        /// 当为 false 时返回的 Visibility 值，默认为 Collapsed
        /// </summary>
        public Visibility FalseValue { get; set; } = Visibility.Collapsed;

        /// <summary>
        /// 是否反转逻辑（true 返回 FalseValue，false 返回 TrueValue）
        /// </summary>
        public bool IsInverted { get; set; }

        /// <summary>
        /// 是否处理 null 值（true：null 视为 false，false：null 抛出异常）
        /// </summary>
        public bool HandleNull { get; set; } = true;

        /// <summary>
        /// null 时的返回值
        /// </summary>
        public Visibility NullValue { get; set; } = Visibility.Collapsed;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 处理 null 值
            if (value == null)
            {
                return HandleNull ? NullValue : throw new ArgumentNullException(nameof(value));
            }

            // 尝试转换为 bool
            bool boolValue;
            if (value is bool b)
            {
                boolValue = b;
            }
            else if (value is bool?)
            {
                var nullableBool = (bool?)value;
                if (!nullableBool.HasValue)
                {
                    return HandleNull ? NullValue : throw new ArgumentException("Value is not a valid boolean");
                }
                boolValue = nullableBool.Value;
            }
            else
            {
                // 尝试从字符串转换
                if (!bool.TryParse(value.ToString(), out boolValue))
                {
                    // 尝试从数字转换
                    if (value is IConvertible convertible)
                    {
                        try
                        {
                            boolValue = convertible.ToBoolean(culture);
                        }
                        catch
                        {
                            return HandleNull ? NullValue : throw new ArgumentException("Value cannot be converted to boolean");
                        }
                    }
                    else
                    {
                        return HandleNull ? NullValue : throw new ArgumentException("Value cannot be converted to boolean");
                    }
                }
            }

            // 处理反转
            if (IsInverted)
            {
                boolValue = !boolValue;
            }

            // 处理参数（支持通过参数反转）
            if (parameter != null)
            {
                string param = parameter.ToString().ToLower();
                if (param == "inverse" || param == "reverse" || param == "opposite")
                {
                    boolValue = !boolValue;
                }
                else if (param == "hidden")
                {
                    // 使用 Hidden 替代 Collapsed
                    return boolValue ? TrueValue : (FalseValue == Visibility.Collapsed ? Visibility.Hidden : FalseValue);
                }
            }

            return boolValue ? TrueValue : FalseValue;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                bool result = visibility == TrueValue;

                // 处理反转
                if (IsInverted)
                {
                    result = !result;
                }

                // 处理参数反转
                if (parameter != null)
                {
                    string param = parameter.ToString().ToLower();
                    if (param == "inverse" || param == "reverse" || param == "opposite")
                    {
                        result = !result;
                    }
                }

                return result;
            }

            return DependencyProperty.UnsetValue;
        }
    }

    /// <summary>
    /// 将布尔值转换为 Visibility 枚举值（反转版本）
    /// </summary>
    public class InverseBooleanToVisibilityConverter : BooleanToVisibilityConverter
    {
        public InverseBooleanToVisibilityConverter()
        {
            IsInverted = true;
        }
    }

    /// <summary>
    /// 将布尔值转换为 Visibility.Visible/Hidden
    /// </summary>
    public class BooleanToHiddenConverter : BooleanToVisibilityConverter
    {
        public BooleanToHiddenConverter()
        {
            FalseValue = Visibility.Hidden;
        }
    }

    /// <summary>
    /// 将布尔值转换为 Visibility.Visible/Hidden（反转版本）
    /// </summary>
    public class InverseBooleanToHiddenConverter : InverseBooleanToVisibilityConverter
    {
        public InverseBooleanToHiddenConverter()
        {
            FalseValue = Visibility.Hidden;
        }
    }
}