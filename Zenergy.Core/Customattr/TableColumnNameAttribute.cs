using System;
using System.Collections.Generic;
using System.Text;

namespace Zenergy.Core.Customattr
{
    [AttributeUsage(AttributeTargets.Property)]
    public class TableColumnNameAttribute : Attribute
    {
        //
        // 摘要:
        //     表上的列名称值，展示出来看的
        public string ColumnName { get; set; } = string.Empty;

        //
        // 摘要:
        //     是否启动，默认为true
        public bool Enable { get; set; } = true;

        //
        // 摘要:
        //     父数据中对应的属性名称，拷数据时使用
        public string ParentPropString { get; set; } = string.Empty;
    }
}
