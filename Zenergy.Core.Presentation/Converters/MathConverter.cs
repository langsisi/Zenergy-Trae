using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Data;

namespace Zenergy.Core.Presentation.Converters
{
    /// <summary>
    /// 数学运算转换器，用于在XAML中执行简单的数学运算
    /// </summary>
    public class MathConverter : IValueConverter
    {
        /// <summary>
        /// 转换值
        /// </summary>
        /// <param name="value">绑定源生成的值</param>
        /// <param name="targetType">绑定目标属性的类型</param>
        /// <param name="parameter">要使用的转换器参数</param>
        /// <param name="culture">要用在转换器中的区域性</param>
        /// <returns>转换后的值</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return value;

            double inputValue;
            if (!double.TryParse(value.ToString(), out inputValue))
                return value;

            string expression = parameter.ToString();
            if (string.IsNullOrEmpty(expression))
                return value;

            // 替换表达式中的x为输入值
            expression = expression.Replace("x", inputValue.ToString());

            try
            {
                // 计算表达式结果
                double result = EvaluateExpression(expression);
                return result;
            }
            catch
            {
                return value;
            }
        }

        /// <summary>
        /// 转换值
        /// </summary>
        /// <param name="value">绑定目标生成的值</param>
        /// <param name="targetType">要转换到的类型</param>
        /// <param name="parameter">要使用的转换器参数</param>
        /// <param name="culture">要用在转换器中的区域性</param>
        /// <returns>转换后的值</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 计算数学表达式
        /// </summary>
        /// <param name="expression">数学表达式</param>
        /// <returns>计算结果</returns>
        private double EvaluateExpression(string expression)
        {
            // 移除空格
            expression = expression.Replace(" ", "");

            // 处理括号
            while (expression.Contains("("))
            {
                int openIndex = expression.LastIndexOf('(');
                int closeIndex = expression.IndexOf(')', openIndex);
                if (closeIndex == -1)
                    break;

                string innerExpression = expression.Substring(openIndex + 1, closeIndex - openIndex - 1);
                double innerResult = EvaluateSimpleExpression(innerExpression);
                expression = expression.Substring(0, openIndex) + innerResult.ToString() + expression.Substring(closeIndex + 1);
            }

            // 计算简单表达式
            return EvaluateSimpleExpression(expression);
        }

        /// <summary>
        /// 计算简单数学表达式（不含括号）
        /// </summary>
        /// <param name="expression">简单数学表达式</param>
        /// <returns>计算结果</returns>
        private double EvaluateSimpleExpression(string expression)
        {
            // 处理乘除
            while (expression.Contains("*") || expression.Contains("/"))
            {
                Match match = Regex.Match(expression, @"(\d+(\.\d+)?)([*/])(\d+(\.\d+)?)");
                if (!match.Success)
                    break;

                double left = double.Parse(match.Groups[1].Value);
                string op = match.Groups[3].Value;
                double right = double.Parse(match.Groups[4].Value);
                double result = 0;

                if (op == "*")
                    result = left * right;
                else if (op == "/")
                    result = left / right;

                expression = expression.Replace(match.Value, result.ToString());
            }

            // 处理加减
            while (expression.Contains("+") || (expression.Contains("-") && !expression.StartsWith("-")))
            {
                // 找到第一个加减运算符（不是开头的负号）
                int opIndex = -1;
                for (int i = 1; i < expression.Length; i++)
                {
                    if (expression[i] == '+' || expression[i] == '-')
                    {
                        opIndex = i;
                        break;
                    }
                }

                if (opIndex == -1)
                    break;

                // 提取左右操作数
                string leftStr = expression.Substring(0, opIndex);
                string rightStr = expression.Substring(opIndex + 1);
                double left = double.Parse(leftStr);
                double right = double.Parse(rightStr);
                double result = 0;

                if (expression[opIndex] == '+')
                    result = left + right;
                else if (expression[opIndex] == '-')
                    result = left - right;

                expression = result.ToString();
            }

            return double.Parse(expression);
        }
    }
}
