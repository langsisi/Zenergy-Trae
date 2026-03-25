using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Zenergy.Core.Extensions
{
    public static class ConvertListExtension
    {
        public static List<string> ConvertToStrings<T>(this List<T> list ,Func<T,object> selector)
        {
            return list.Select(item =>
            {
                var value = selector(item);
                return value?.ToString() ?? string.Empty;
            }).ToList();
        }
    }
}
