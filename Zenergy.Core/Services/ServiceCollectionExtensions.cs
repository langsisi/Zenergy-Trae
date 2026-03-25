using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Services.Implementations.LogService;
using Zenergy.Core.Services.Implementations.DeviceService.Siemens;
using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Core.Services.Implementations.DeviceService.EIP_Inovance;

namespace Zenergy.Core.Services
{
    /// <summary>
    /// 服务集合扩展类
    /// 提供统一的服务注册和配置方法
    /// </summary>
    /// <remarks>
    /// 使用示例：
    /// <code>
    /// var services = new ServiceCollection();
    /// services.RegisterCoreServices();
    /// services.ConfigureLogging(options => {
    ///     options.LogFilePath = "CustomLogs";
    /// });
    /// </code>
    /// </remarks>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 注册核心服务
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合，支持链式调用</returns>
        /// <remarks>
        /// 注册的服务包括：
        /// 1. ILogService - 日志服务（单例）
        /// 2. PLC_SiemensFactory - 西门子PLC服务工厂（单例）
        /// 3. JsonRepository&lt;T&gt; - JSON仓储（瞬态）
        /// </remarks>
        public static IServiceCollection RegisterCoreServices(this IServiceCollection services)
        {
            // 注册日志服务（单例模式）
            services.AddSingleton<ILogService, LogService>();

            // 配置日志选项
            services.AddOptions<LogOptions>()
                .Configure(options =>
                {
                    // 默认配置
                    options.EnableDatabaseLog = true;
                    options.EnableFileLog = true;
                    options.LogFilePath = "Logs";
                    options.IsCleanExpiredLogFolders = true;
                    options.ExpirationDays = 30;
                });

            // 注册西门子PLC服务工厂（单例模式）
            services.AddSingleton<PLC_SiemensFactory>();
            // 注册EIP_Inovance服务工厂（单例模式）
            services.AddSingleton<EIP_InovanceFactory>();

            // 注册JsonRepository作为泛型服务（瞬态模式）
            services.AddTransient(typeof(JsonRepository<>));

            return services;
        }

        /// <summary>
        /// 配置日志服务选项
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <param name="configure">配置委托</param>
        /// <returns>服务集合，支持链式调用</returns>
        /// <remarks>
        /// 使用此方法可以覆盖默认的日志配置
        /// </remarks>
        public static IServiceCollection ConfigureLogging(this IServiceCollection services, Action<LogOptions> configure)
        {
            services.AddOptions<LogOptions>().Configure(configure);
            return services;
        }
    }
}