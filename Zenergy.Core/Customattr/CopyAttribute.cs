using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Customattr
{
    [AttributeUsage(AttributeTargets.Property)]
    public class CopyAttribute : Attribute
    {
        //
        // 摘要:
        //     目标对象的属性名称列表
        public List<string> DestinationNameList { get; } = new List<string>();

        public CopyAttribute(params string[] args)
        {
            if (args.Length != 0)
            {
                DestinationNameList.AddRange(args);
            }
        }
    }
}
