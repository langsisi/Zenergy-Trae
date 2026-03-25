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
using Zenergy.Entity.DomainModels;
using Zenergy.Template.Views.Pages;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// MOM历史日志视图模型
    /// </summary>
    public partial class MOM_HistoricalLogViewModel : ViewModel
    {
        #region 私有变量

        private readonly string _pageName;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="navigationService">导航服务</param>
        public MOM_HistoricalLogViewModel(INavigationService navigationService) : base()
        {
            _pageName = "MOM历史日志";
        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 开始日期时间
        /// </summary>
        [ObservableProperty]
        public DateTime _startDateTime;

        /// <summary>
        /// 结束日期时间
        /// </summary>
        [ObservableProperty]
        public DateTime _endDateTime;

        #endregion

        #region 公开方法

        /// <summary>
        /// 页面切换
        /// </summary>
        /// <param name="obj">切换对象</param>
        [RelayCommand]
        private void PageSwitch(object obj)
        {

        }

        #endregion

    }
}
