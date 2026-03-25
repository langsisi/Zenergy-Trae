using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Services.Implementations.DeviceService.Siemens;
using Zenergy.Core.Presentation;
using Zenergy.Core.Enums;
using Zenergy.Core.Extensions;
using Zenergy.Core.Utilities;
using Zenergy.Entity.DomainModels.Core.Enms;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.Repositories;
using ZstdSharp.Unsafe;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// 设备调试视图模型
    /// </summary>
    public partial class DeviceDebugViewModel : ViewModel
    {
        #region 私有变量

        private readonly PLC_SiemensFactory _factory;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="navigationService">导航服务</param>
        /// <param name="deviceFactory">设备工厂</param>
        public DeviceDebugViewModel(INavigationService navigationService, PLC_SiemensFactory factory)
        {
            _factory = factory;
            _factory.CreateDevice(CPUType.S71500, "192.168.0.1", 0, 1);
        }

        #endregion

    }
}
