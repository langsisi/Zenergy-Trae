using Dm.util;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Security.AccessControl;
using System.Waf.Applications;
using System.Windows.Controls;
using Wpf.Ui;
using Wpf.Ui.Abstractions.Controls;
using Zenergy.Core.Configuration;
using Zenergy.Core.Customattr;
using Zenergy.Core.Utilities.Asm;
using Zenergy.Template.Services;
using Zenergy.Template.Services.Contracts;
using Zenergy.Template.ViewModels.Pages;
using Zenergy.Template.ViewModels.Windows;
using Zenergy.Template.Views.Pages;
using Zenergy.Template.Views.Windows;
using Zenery.Template.Services;

namespace Zenergy.Template
{
    public static class StartUp
    {
        /// <summary>
        /// 加载全部界面
        /// </summary>
        /// <param name="service"></param>
        [StartUp(2)]
        public static void AddWpfServices(this IServiceCollection services)
        {
            // App Host
            _ = services.AddHostedService<ApplicationHostService>();
            // 依赖注入主窗体
            _ = services.AddSingleton<IWindow, MainWindow>();
            _ = services.AddSingleton<INavigationService, NavigationService>();
            _ = services.AddSingleton<ISnackbarService, SnackbarService>();
            _ = services.AddSingleton<IContentDialogService, ContentDialogService>();
            _ = services.AddSingleton<WindowsProviderService>();
            //1.注入ViewModel
            services.GetViewModelServices();
            //2.注入界面View
            services.GetPagesServices();
        }

        /// <summary>
        /// 依赖注入View
        /// 界面注入条件
        /// 1.在注入界面View时，必须先注入ViewMode
        /// 2.必须实现INavigableView接口
        /// </summary>
        /// <param name="services"></param>
        static void GetPagesServices(this IServiceCollection services)
        {
            // 获取当前程序集
            Assembly[] assemblies = AssemblyInspector.GetAllAssemblyInAssembly();
            foreach (var assemblie in assemblies)
            {
                foreach (Type t in assemblie.GetTypes().Where(t => t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(INavigableView<>))|| t.BaseType == typeof(Page)).ToList())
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

        /// <summary>
        /// 依赖注入ViewModel
        /// 1.ViewModel必须继承Core.Common.ViewModel
        /// </summary>
        /// <param name="services"></param>
        static void GetViewModelServices(this IServiceCollection services)
        {
            foreach (var assemblie in AppSetting.Assemblies)
            {
                foreach (Type t in assemblie.GetTypes().Where(t =>
                        IsSubclassOfGeneric(t, typeof(Zenergy.Core.Presentation.ViewModel))).ToList()) // 基类的泛型定义匹配指定类型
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

        /// <summary>
        /// 检查类型是否是指定泛型类型的子类
        /// </summary>
        /// <param name="type">要检查的类型</param>
        /// <param name="genericType">泛型类型</param>
        /// <returns>是否是子类</returns>
        static bool IsSubclassOfGeneric(Type type, Type genericType)
        {
            // 检查直接基类
            if (type.BaseType == genericType)
            {
                return true;
            }

            // 检查间接基类
            if (type.BaseType != null && type.BaseType != typeof(object))
            {
                return IsSubclassOfGeneric(type.BaseType, genericType);
            }

            return false;
        }
    }
}
