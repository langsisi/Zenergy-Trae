using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Services.Implementations.DeviceService.Siemens
{
    public enum CPUType
    {
        //
        // 摘要:
        //     S7 200 cpu type
        S7200 = 0,
        //
        // 摘要:
        //     Siemens Logo 0BA8
        Logo0BA8 = 1,
        //
        // 摘要:
        //     S7 200 Smart
        S7200Smart = 2,
        //
        // 摘要:
        //     S7 300 cpu type
        S7300 = 10,
        //
        // 摘要:
        //     S7 400 cpu type
        S7400 = 20,
        //
        // 摘要:
        //     S7 1200 cpu type
        S71200 = 30,
        //
        // 摘要:
        //     S7 1500 cpu type
        S71500 = 40
    }
}
