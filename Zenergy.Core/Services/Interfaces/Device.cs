using System;
using System.Collections.Generic;
using System.Text;

namespace Zenergy.Core.Services.Interfaces
{

    /// <summary>
    /// 设备抽象基类
    /// 提供与不同类型设备对接的统一接口，实现工厂模式
    /// </summary>
    /// <remarks>
    /// 支持的设备类型：
    /// - 西门子设备（Siemens）
    /// - 欧姆龙设备（Omron）
    /// - 汇川设备（Inovance）
    /// </remarks>
    public abstract class Device
    {
        /// <summary>
        /// 获取设备连接状态
        /// </summary>
        public bool IsConnected { get; private set; } = false;

        /// <summary>
        /// 获取设备名称
        /// </summary>
        /// <exception cref="NotImplementedException">未实现时抛出</exception>
        public string DeviceName => throw new NotImplementedException();

        /// <summary>
        /// 连接设备
        /// </summary>
        /// <returns>连接是否成功</returns>
        public abstract bool Connect();

        /// <summary>
        /// 断开设备连接
        /// </summary>
        /// <returns>断开是否成功</returns>
        public abstract bool Disconnect();

        /// <summary>
        /// 从设备读取数据
        /// </summary>
        /// <param name="address">起始地址</param>
        /// <param name="length">读取长度</param>
        /// <returns>读取到的字节数组</returns>
        public abstract byte[] ReadData(int address, int length);

        /// <summary>
        /// 向设备写入数据
        /// </summary>
        /// <param name="address">起始地址</param>
        /// <param name="data">要写入的字节数组</param>
        /// <returns>写入是否成功</returns>
        public abstract bool writeData(int address, byte[] data);
    }
}