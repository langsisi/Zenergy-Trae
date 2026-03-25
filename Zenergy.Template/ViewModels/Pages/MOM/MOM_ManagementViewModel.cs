using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Wpf.Ui;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Presentation;
using Zenergy.Core.UserManage;
using Zenergy.Core.BaseProvider;
using Zenergy.Entity.DomainModels;
using Zenergy.Template.Views.Pages;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// MES管理视图模型
    /// </summary>
    public partial class MOM_ManagementViewModel : ViewModel
    {
        #region 私有变量

        private readonly string _pageName;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="navigationService">导航服务</param>
        public MOM_ManagementViewModel(INavigationService navigationService) : base()
        {
            _pageName = "MOM管理";
        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 页面可见性
        /// </summary>
        [ObservableProperty]
        public Visibility _visibility = Visibility.Hidden;

        /// <summary>
        /// 当前页面名称
        /// </summary>
        [ObservableProperty]
        private string _currentPageName;

        /// <summary>
        /// 当前页面
        /// </summary>
        [ObservableProperty]
        private object _currentPage;

        #endregion

        #region 公开方法

        /// <summary>
        /// 页面切换
        /// </summary>
        /// <param name="obj">切换对象</param>
        [RelayCommand]
        private void PageSwitch(object obj)
        {
            CurrentPage = null;
            CurrentPageName = obj?.ToString();
            Type t = null;
            Visibility = Visibility.Hidden;

            switch (CurrentPageName)
            {
                case "主界面":
                    t = typeof(MOM_HomePage);
                    Visibility = Visibility.Visible;
                    break;
                case "主界面(极卷)":
                    t = typeof(MOM_HomeExtremeScrollPage);
                    Visibility = Visibility.Visible;
                    break;
                case "数据统计":
                    t = typeof(MOM_DataStatisticsPage);
                    break;
                case "实时日志":
                    break;
                case "历史日志":
                    t = typeof(MOM_HistoricalLogPage);
                    break;
                case "MOM-->PC":
                    t = typeof(MOM_ProcessParametersIssuedPage);
                    break;
                case "PC-->MOM":
                    t = typeof(MOM_ProcessParametersIssuedPage);
                    break;
                case "MOM->PC":
                    t = typeof(MOM_ProcessParametersIssuedPage);
                    break;
                case "PC->MOM":
                    t = typeof(MOM_ProcessParametersIssuedPage);
                    break;
                case "MOM参数":
                    t = typeof(MOM_ParamSettingPage);
                    break;
                case "联机参数":
                    t = typeof(MOM_OnlinePage);
                    break;
                default:
                    return;
            }

            if (t != null)
            {
                try
                {
                    CurrentPage = Provider.Host.Services.GetService(t);
                }
                catch
                {
                    MessageBox.Show($"{CurrentPageName}页面加载失败", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

    }
}
