using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Wpf.Ui.Abstractions.Controls;
using Zenergy.Core.BaseProvider;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Services.Implementations.LogService;
using Zenergy.Core.Customattr;
using Zenergy.Core.Utilities.Asm;
using Zenergy.Core.BaseProvider;
using Zenergy.Core.WCFHelper;

namespace Zenergy.Core.Configuration
{
    public static class AppSetting
    {

        public static IConfiguration Configuration { get; private set; }
        public static SqlSugar.DbType DBType
        {
            get { return System.Enum.Parse<SqlSugar.DbType>(_connection.DBType); }
        }
        /// <summary>
        /// 数据库连接字符串
        /// </summary>
        public static string DbConnectionString
        {
            get { return _connection.DbConnectionString; }
        }
        public static string RedisConnectionString
        {
            get { return _connection.RedisConnectionString; }
        }
        public static bool UseRedis
        {
            get { return _connection.UseRedis; }
        }
        public static bool UseSignalR
        {
            get { return _connection.UseSignalR; }
        }
        public static bool ShowSqlLog = true;
        private static Connection _connection;
        /// <summary>
        /// 日志参数配置初始化
        /// </summary>

        private static LogOptions _logOptions;
        public static LogOptions LogOptions {
            get {
                _logOptions.ConnectionString = DbConnectionString;
                _logOptions.DbType = DBType;
                return _logOptions;
            } 
        }

        private static Assembly[] assemblies;
        public static Assembly[] Assemblies { get => assemblies; private set => assemblies=value; } 
        /// <summary>
        /// 用于数据库
        /// </summary>
        public static CreateMember CreateMember { get; private set; }
        public static ModifyMember ModifyMember { get; private set; }
        public static JsonConfig _jsonConfig;
        public static string JsonPath { get => _jsonConfig.Path; }

        public static WCFMESHelper WCFMESHelper { get; set; }
        public static void Init(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<Connection>(configuration.GetSection("Connection"));
            services.Configure<LogOptions>(configuration.GetSection("LogOptions"));
            services.Configure<CreateMember>(configuration.GetSection("CreateMember"));
            services.Configure<ModifyMember>(configuration.GetSection("ModifyMember"));
            services.Configure<JsonConfig>(configuration.GetSection("JsonConfig"));
            var provider = services.BuildServiceProvider();
            //设置修改或删除时需要设置为默认用户信息的字段
            CreateMember = provider.GetRequiredService<IOptions<CreateMember>>().Value ?? new CreateMember();
            ModifyMember = provider.GetRequiredService<IOptions<ModifyMember>>().Value ?? new ModifyMember();
            _connection = provider.GetRequiredService<IOptions<Connection>>().Value;
            _logOptions = provider.GetRequiredService<IOptions<LogOptions>>().Value  ?? new LogOptions();
            _logOptions = provider.GetRequiredService<IOptions<LogOptions>>().Value  ?? new LogOptions();
            _jsonConfig = provider.GetRequiredService<IOptions<JsonConfig>>().Value  ?? new JsonConfig();
            Assemblies = AssemblyInspector.GetAllAssemblyInAssembly();
            services.AddServices();

        }
        /// <summary>
        /// 通过反射获取全部标记特性需要初始化的方法StartUpAttribute
        /// </summary>
        /// <param name="services"></param>
        private static void AddServices(this IServiceCollection services)
        {
            List<MethodInfo> methodInfos = new List<MethodInfo>();
            foreach (var assemblie in Assemblies)
            {
                foreach (Type type in assemblie.GetTypes())
                {

                    var methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static).Where(m => m.GetCustomAttribute(typeof(StartUpAttribute)) != null).ToList();
                    methodInfos.AddRange(methods);
                }
            }
            var orderMethods = methodInfos.OrderBy(x => x.GetCustomAttribute<StartUpAttribute>().Order).ToList();
            foreach (var method in orderMethods)
            {
                try
                {
                    method.Invoke(null, new object[] { services });
                }
                catch (Exception ex)
                {
                    ILogService log = Provider.Host.Services.GetRequiredService<ILogService>();
                    log.LogSystemError(ex.Message, ex);
                }
            }
        }

    }
    /// <summary>
    /// 数据库连接对象
    /// </summary>
    public class Connection
    {
        public string DBType { get; set; }
        public string DbConnectionString { get; set; }
        public string RedisConnectionString { get; set; }
        public bool UseRedis { get; set; }
        public bool UseSignalR { get; set; }
    }
    public class ModifyMember : TableDefaultColumns
    {
    }
    public class CreateMember : TableDefaultColumns
    {
    }

    public abstract class TableDefaultColumns
    {
        public string UserIdField { get; set; }
        public string UserNameField { get; set; }
        public string DateField { get; set; }
    }

    public class JsonConfig
    {
        public string Path { get; set; }
    }
}
