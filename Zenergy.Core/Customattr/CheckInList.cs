using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Customattr
{
    //
    // 摘要:
    //     检测值在列表中，不能是其它值
    [AttributeUsage(AttributeTargets.Property)]
    public class CheckInList : Attribute
    {
        public object[] ToCheckList { get; set; }
    }
}
