
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Entity.AttributeManager
{
    /// <summary>
    /// 用于表格列的名称、类型、是否只读、是否显示、排序、语言等属性
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class DataGridAttribute : Attribute
    {
        /// <summary>
        /// 语言
        /// </summary>
        private string Language { get; set; }
        /// <summary>
        /// 列名
        /// </summary>
        public string ColumnName { get; set; }
        /// <summary>
        /// 列的类型
        /// </summary>
        public Type? ColumnType { get; set; } 
        /// <summary>
        /// 是否只读
        /// </summary>
        public bool ReadOnly { get; set; }
        /// <summary>
        /// 是否显示
        /// </summary>
        public bool Display {get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set;  }=0;


        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="columnName">列名</param>
        /// <param name="display">是否显示</param>
        /// <param name="readOnly">是否只读</param>
        /// <param name="order">排序</param>
        /// <param name="columnType">列类型</param>
        public DataGridAttribute(string columnName,bool display, bool readOnly=false, int order=0, Type columnType=null)
        { 
            ColumnName = columnName;
            ColumnType = columnType;
            ReadOnly = readOnly;
            Display = display;
            Order = order;
        }


    }
}
