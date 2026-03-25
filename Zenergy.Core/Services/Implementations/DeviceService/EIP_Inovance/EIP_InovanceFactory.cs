using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Core.Services.Interfaces;

namespace Zenergy.Core.Services.Implementations.DeviceService.EIP_Inovance
{
    /// <summary>
    /// EIP设备工厂类
    /// 1.设备对接统一入口
    /// 2.在扩展新设备类型时需要完善CreateDevice的设备类型
    /// </summary>
    public class EIP_InovanceFactory : IDisposable
    {
        private readonly ILogService _logService;
        private readonly List<EIP_Inovance> _devices = new List<EIP_Inovance>();

        /// <summary>
        /// 工厂类构造函数：注入日志服务
        /// </summary>
        /// <param name="logService">日志服务</param>
        public EIP_InovanceFactory(ILogService logService)
        {
            _logService = logService ?? throw new ArgumentNullException(nameof(logService));
        }

        /// <summary>
        /// 创建EIP设备/获取已存在的设备对象
        /// </summary>
        /// <param name="deviceType">设备类型</param>
        /// <param name="ip">IP地址</param>
        /// <param name="port">端口号</param>
        /// <returns>EIP设备对象</returns>
        public EIP_Inovance CreateDevice(EIPType deviceType, string ip, int port = 44818)
        {
            var existingDevice = _devices.FirstOrDefault(d => d.IpAddress == ip && d.Port == port);
            if (existingDevice != null)
            {
                return existingDevice;
            }

            var device = new EIP_Inovance(_logService, deviceType, ip, port);
            _devices.Add(device);
            _logService.LogPlcInfo($"EIP设备创建: IP={ip}, Port={port}, Type={deviceType}");
            return device;
        }

        /// <summary>
        /// 断开指定EIP设备连接
        /// </summary>
        /// <param name="ip">IP地址</param>
        /// <param name="port">端口号</param>
        /// <returns>是否成功断开</returns>
        public bool DisconnectDevice(string ip, int port = 44818)
        {
            var device = _devices.FirstOrDefault(d => d.IpAddress == ip && d.Port == port);
            if (device != null)
            {
                try
                {
                    device.Disconnect();
                    _devices.Remove(device);
                    device.Dispose();
                    return true;
                }
                catch (Exception ex)
                {
                    _logService?.LogPlcWarn($"断开EIP设备连接失败: IP={ip}, 错误: {ex.Message}");
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 断开指定EIP设备连接（通过设备对象）
        /// </summary>
        /// <param name="device">EIP设备对象</param>
        /// <returns>是否成功断开</returns>
        public bool DisconnectDevice(EIP_Inovance device)
        {
            if (device != null && _devices.Contains(device))
            {
                try
                {
                    device.Disconnect();
                    _devices.Remove(device);
                    device.Dispose();
                    return true;
                }
                catch (Exception ex)
                {
                    _logService?.LogPlcError($"断开EIP设备连接失败: IP={device.IpAddress}, 错误: {ex.Message}");
                    return false;
                }
            }
            return false;
        }

        /// <summary>
        /// 断开所有EIP设备连接
        /// </summary>
        public void DisconnectAllDevices()
        {
            foreach (var device in _devices.ToList())
            {
                try
                {
                    device.Disconnect();
                    device.Dispose();
                }
                catch (Exception ex)
                {
                    _logService?.LogPlcError($"断开EIP设备连接失败: IP={device.IpAddress}, 错误: {ex.Message}");
                }
            }
            _devices.Clear();
        }

        /// <summary>
        /// 获取所有已创建的EIP设备
        /// </summary>
        /// <returns>EIP设备列表</returns>
        public IReadOnlyList<EIP_Inovance> GetAllDevices()
        {
            return _devices.AsReadOnly();
        }

        /// <summary>
        /// 检查指定EIP设备是否已连接
        /// </summary>
        /// <param name="ip">IP地址</param>
        /// <param name="port">端口号</param>
        /// <returns>是否已连接</returns>
        public bool IsDeviceConnected(string ip, int port = 44818)
        {
            var device = _devices.FirstOrDefault(d => d.IpAddress == ip && d.Port == port);
            return device?.IsConnected ?? false;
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
