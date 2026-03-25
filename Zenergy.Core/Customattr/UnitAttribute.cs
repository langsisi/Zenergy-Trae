using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhenergy.Core.Customattr
{
    /// <summary>
    /// 单位特性
    /// </summary>
    [AttributeUsage(AttributeTargets.Property|AttributeTargets.Field)]
    public class UnitAttribute:Attribute
    {
        public string Unit { get; set; }
        public UnitAttribute(string unit) 
        {
            this.Unit = unit;
        }
    }
}
