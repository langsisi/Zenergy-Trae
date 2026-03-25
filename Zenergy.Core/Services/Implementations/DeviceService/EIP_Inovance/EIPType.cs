using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zenergy.Core.Services.Implementations.DeviceService.EIP_Inovance
{
    /// <summary>
    /// EIP设备类型枚举
    /// </summary>
    public enum EIPType
    {
        /// <summary>
        /// 汇川PLC
        /// </summary>
        InovancePLC = 1,

        /// <summary>
        /// 汇川HMI
        /// </summary>
        InovanceHMI = 2,

        /// <summary>
        /// 汇川伺服
        /// </summary>
        InovanceServo = 3
    }
}
