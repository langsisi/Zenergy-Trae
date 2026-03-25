using System;
using System.Collections.Generic;
using System.Text;

namespace Zenergy.Core.Enums.Logging
{
    /// <summary>
    /// 日志类型
    /// </summary>
    public enum LogType
    {
        /// <summary>
        /// 系统日志
        /// </summary>
        System = 1,

        /// <summary>
        /// MOM日志
        /// </summary>
        Mom = 2,

        /// <summary>
        /// 操作日志
        /// </summary>
        Operation = 3,

        /// <summary>
        /// 工位日志
        /// </summary>
        Station = 4,

        /// <summary>
        /// PLC日志
        /// </summary>
        Plc = 5
    }
}
