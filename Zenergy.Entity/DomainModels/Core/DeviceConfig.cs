using System;
using System.Collections.Generic;
using System.Text;

namespace Zenergy.Core.Common.DeviceService
{
    public class DeviceConfig
    {
        public string Name { get; set; }//设备名称
        public string Type { get; set; }//设备类型
        public string IP{get;set;}//IP地址
        public int Port{get;set;}//端口号
        public int Timeout { get; set; } = 5000;//超时时间

    }
}
