using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Zenergy.Entity.DomainModels.Core.Enms
{
    public enum DeviceType
    {
        [Description("西门子")]
        Siemens=0,
        [Description("汇川")]
        INOVANCE=1,
        [Description("欧姆龙")]
        OMRON=3,
    }
}
