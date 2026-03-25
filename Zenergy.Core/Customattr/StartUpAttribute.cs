using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Customattr
{
    /// <summary>
    /// 用于系统初始化时加载
    /// </summary>
    [AttributeUsage(AttributeTargets.Method)]
    public class StartUpAttribute : Attribute
    {
        public int Order { get; set; }
        public StartUpAttribute(int order = 0)
        {
            Order = order;
        }
    }
}
