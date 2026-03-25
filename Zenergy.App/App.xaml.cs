using Lepo.i18n.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SqlSugar;
using System.Diagnostics.Metrics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using System.Windows;
using Wpf.Ui.DependencyInjection;
using Zenergy.Core;
using Zenergy.Core.BaseProvider;
using Zenergy.Core.Configuration;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.UserManage;
using Zenergy.Core.WCFHelper;
using Zenergy.Sys;
using Zenergy.Template;
using Zenergy.Template.Resources;
using Zenergy.Template.Utilities;
namespace Zenergy
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

        public static new App Current => (App)Application.Current;
        /// <summary>
        /// Occurs when the application is closing.
        /// </summary>
        private void OnExit(object sender, ExitEventArgs e)
        {
            Provider.Host?.StopAsync().Wait();

            Provider.Host?.Dispose();
        }



        private void OnStartup(object sender, StartupEventArgs e)
        {
            #region 解决多开问题
            //const int Port = 51315;
            //UdpClient guard = null;
            //try
            //{
            //    guard = new UdpClient();
            //    guard.Client.Bind(new IPEndPoint(IPAddress.Any, Port));
            //}
            //catch (SocketException)
            //{
            //    MessageBox.Show("This application is already running.",
            //                    "Information", MessageBoxButton.OK, MessageBoxImage.Information);

            //    Shutdown();
            //}
            //finally
            //{
            //    guard?.Close();
            //}
            try
            {

                var mutex = new Mutex(true, "Zenergy", out var createdNew);
                if (!createdNew)
                {
                    MessageBox.Show(@"This application is running.", @"Information:", MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    Shutdown(); 
                    return;
                }
            }
            catch (Exception ex)
            {
                MsgHelper.ShowError(ex.Message);
                Shutdown();
            }
            #endregion
            Provider.Host = Host.CreateDefaultBuilder()
            .ConfigureAppConfiguration(c =>
            {
                _ = c.SetBasePath(AppContext.BaseDirectory);
            })
            .ConfigureServices((_1, services) =>
            {
                _ = services.AddNavigationViewPageProvider();
                var configuration = new ConfigurationBuilder()//配置构建器
                                                              //2.配置读取appsettings.json配置文件；
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
                //3.系统初始化配置参数
                AppSetting.Init(services, configuration);


                _ = services.AddStringLocalizer(b =>
                {
                    b.FromResource<Translations>(new("pl-PL"));
                });
            }).Build();


            // 初始化log4net
            log4net.Config.XmlConfigurator.Configure(new FileInfo("log4net.config"));
            //MOM初始化

            AppSetting.WCFMESHelper = Provider.Host.Services.GetRequiredService<WCFMESHelper>();
            //string s = "1", s1 = "2", s2 = "12";
            ////心跳
            //AppSetting.WCFMESHelper.EqptAlive("EAP", "P050RY001", ref s,ref s1,ref s2);
            ////获取工单
            //AppSetting.WCFMESHelper.WipOrderRequest("EAP", "P0500R999", ref s, ref s1, ref s2);
            ////工单绑定
            //AppSetting.WCFMESHelper.EqptWipOrder("EAP", "P0500R999", "T037460", "001000001628", ref s, ref s1, ref s2);

            Provider.Host.Start();

        }
    }
}