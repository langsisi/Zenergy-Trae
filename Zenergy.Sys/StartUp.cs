using log4net.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Configuration;
using Zenergy.Core.Customattr;
using Zenergy.Core.Utilities.Asm;
using Zenergy.Sys.Repositories;

namespace Zenergy.Sys
{
    public static class StartUp
    {
        /// <summary>
        /// 面向数据库查询方法的方法注入，后期配合代码生成器使用
        /// </summary>
        /// <param name="service"></param>
        [StartUp(1)]
        public static void AddDataServices(this IServiceCollection services)
        {
                services.GetServices();
        }

        // 进行json查询的服务进行注册
        static void GetServices(this IServiceCollection services)
        {

            // 获取当前程序集
            foreach (var assemblie in AppSetting.Assemblies)
            {
                foreach (Type t in assemblie.GetTypes().Where(t =>t.IsClass && !t.IsAbstract && t.BaseType!=null &&
                    t.BaseType.IsGenericType && t.BaseType.GetGenericTypeDefinition() == typeof(JsonRepository<>)).ToList())
                {
                    try
                    {
                        services.AddSingleton(t);
                    }
                    catch (Exception ex)
                    {

                        throw new Exception($"无法加载程序集 {assemblie.FullName}: {ex.Message}");
                    }
                }
            }
        }
    }
}
