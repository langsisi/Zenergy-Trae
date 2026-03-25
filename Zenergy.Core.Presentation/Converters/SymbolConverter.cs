using FluentIcons.Common;
using System;

namespace Zenergy.Core.Presentation.Converters
{
    public static class SymbolConverter
    {
        /// <summary>
        /// 字符串转Symbol枚举（容错：转换失败返回默认值）
        /// </summary>
        public static Symbol StringToSymbol(string iconStr)
        {
            if (string.IsNullOrWhiteSpace(iconStr))
                return Symbol.NavigationPerson; // 默认图标

            // 尝试转换，失败返回默认值
            if (Enum.TryParse<Symbol>(iconStr, true, out var symbol))
                return symbol;
            return Symbol.NavigationPerson;
        }
    }
}