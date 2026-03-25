using S7.Net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Customattr;
using Zenergy.Core.Extensions.Asm;
using Zenergy.Core.Utilities.Asm;

namespace Zenergy.Core.Services.Implementations.DeviceService.Siemens
{
    /// <summary>
    /// 1.设备对接统一入口
    /// 2.在扩展新设备类型时需要完善CreateDevice的设备类型
    /// </summary>
    public class PLC_SiemensFactory : IDisposable
    {
        ILogService _logService;
        /// <summary>
        /// 工厂类构造函数：注入日志服务
        /// </summary>
        /// <param name="logService">日志服务</param>
        public PLC_SiemensFactory(ILogService logService)
        {
            _logService = logService ?? throw new ArgumentNullException(nameof(logService));
        }

        private List<PLC_Siemens> PLCs { get; set; } = new List<PLC_Siemens>();

        /// <summary>
        /// 创建PLC设备/获取已存在的PLC设备对象
        /// </summary>
        /// <param name="cpu">CPU类型</param>
        /// <param name="ip">IP地址</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">槽号</param>
        /// <returns>PLC设备对象</returns>
        public PLC_Siemens CreateDevice(CPUType cpu, string ip, short rack, short slot)
        {
            var plcs = PLCs.Where(x => x.IpAddress == ip && x.CpuType == (S7.Net.CpuType)cpu).ToList();
            if (plcs != null && plcs.Count > 0)
            {
                return plcs.FirstOrDefault();
            }
            var p = new PLC_Siemens(_logService, (S7.Net.CpuType)cpu, ip, rack, slot);
            PLCs.Add(p);
            _logService.LogPlcInfo($"PLC创建: IP={ip}, CPU={cpu}, Rack={rack}, Slot={slot}");
            return p;
        }

        /// <summary>
        /// 断开指定PLC连接
        /// </summary>
        /// <param name="cpu">CPU类型</param>
        /// <param name="ip">IP地址</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">槽号</param>
        /// <returns>是否成功断开</returns>
        public bool DisconnectDevice(CpuType cpu, string ip, short rack, short slot)
        {
            var plc = PLCs.FirstOrDefault(x => x.IpAddress == ip && x.CpuType == cpu);
            if (plc != null)
            {
                try
                {
                    plc.Disconnect();
                    PLCs.Remove(plc);
                    plc.Dispose();
                    return true;
                }
                catch (Exception ex)
                {
                    _logService?.LogPlcWarn($"断开PLC连接失败: IP={ip}, 错误: {ex.Message}");
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 断开指定PLC连接（通过PLC对象）
        /// </summary>
        /// <param name="plc">PLC对象</param>
        /// <returns>是否成功断开</returns>
        public bool DisconnectDevice(PLC_Siemens plc)
        {
            if (plc != null && PLCs.Contains(plc))
            {
                try
                {
                    plc.Disconnect();
                    PLCs.Remove(plc);
                    plc.Dispose();
                    return true;
                }
                catch (Exception ex)
                {
                    _logService?.LogPlcError($"断开PLC连接失败: IP={plc.IpAddress}, 错误: {ex.Message}");
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 断开所有PLC连接
        /// </summary>
        public void DisconnectAllDevices()
        {
            foreach (var plc in PLCs.ToList())
            {
                try
                {
                    plc.Disconnect();
                    plc.Dispose();
                }
                catch (Exception ex)
                {
                    _logService?.LogPlcError($"断开PLC连接失败: IP={plc.IpAddress}, 错误: {ex.Message}");
                }
            }
            PLCs.Clear();
        }

        /// <summary>
        /// 获取所有已创建的PLC设备
        /// </summary>
        /// <returns>PLC设备列表</returns>
        public IReadOnlyList<PLC_Siemens> GetAllDevices()
        {
            return PLCs.AsReadOnly();
        }

        /// <summary>
        /// 检查指定PLC是否已连接
        /// </summary>
        /// <param name="cpu">CPU类型</param>
        /// <param name="ip">IP地址</param>
        /// <param name="rack">机架号</param>
        /// <param name="slot">槽号</param>
        /// <returns>是否已连接</returns>
        public bool IsDeviceConnected(CpuType cpu, string ip, short rack, short slot)
        {
            var plc = PLCs.FirstOrDefault(x => x.IpAddress == ip && x.CpuType == cpu);
            return plc?.IsConnected ?? false;
        }

        #region IDisposable

        private bool _disposed = false;

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        /// <param name="disposing">是否释放托管资源</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    DisconnectAllDevices();
                }
                _disposed = true;
            }
        }

        #endregion
    }
}
