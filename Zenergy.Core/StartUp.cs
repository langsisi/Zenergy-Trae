using log4net;
using log4net.Core;
using log4net.Repository;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Text;
using System.Windows;
using Zenergy.Core.Configuration;
using Zenergy.Core.Customattr;
using Zenergy.Core.Services;
using Zenergy.Core.UserManage;
using Zenergy.Core.Utilities;
using Zenergy.Core.WCFHelper;
using static WCFHelper.WsWcfServiceClient;

namespace Zenergy.Core
{
    /// <summary>
    /// 系统启动类
    /// 提供系统启动时的核心服务注册和初始化功能
    /// </summary>
    /// <remarks>
    /// 通过 StartUp 特性控制执行顺序，数值越小执行越早
    /// </remarks>
    public static class StartUp
    {
        /// <summary>
        /// 添加核心服务
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <remarks>
        /// 执行顺序：0（最先执行）
        /// 
        /// 功能说明：
        /// 1. 清理过期日志文件
        /// 2. 注册核心服务（日志、设备、仓储）
        /// 3. 注册用户上下文服务
        /// </remarks>
        [StartUp(0)]
        public static void AddCoreServices(this IServiceCollection services)
        {
            // 软件启动时清空30天前的日志记录
            LogCleaner.CleanExpiredLogFolders();
            
            // 注册核心服务（日志服务、设备服务、JSON仓储）
            services.RegisterCoreServices();
            
            // 注册用户上下文服务（单例模式）
            services.AddSingleton<UserContext>();

            // 对接MOM服务
            
            services.AddSingleton<WCFMESHelper>();
        }
    }
}
