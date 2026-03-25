using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;
using Wpf.Ui.Extensions;
using Zenergy.Core.Presentation;
using Color = System.Windows.Media.Color;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// 系统设置视图模型
    /// </summary>
    public sealed partial class Sys_SettingsViewModel : ViewModel
    {
        #region 私有变量

        private readonly INavigationService _navigationService;
        private bool _isInitialized = false;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="navigationService">导航服务</param>
        public Sys_SettingsViewModel(INavigationService navigationService) : base()
        {
            _navigationService = navigationService;
            InitializeViewModel();
        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 应用程序版本
        /// </summary>
        [ObservableProperty]
        private string _appVersion = string.Empty;

        /// <summary>
        /// 当前应用程序主题
        /// </summary>
        [ObservableProperty]
        private ApplicationTheme _currentApplicationTheme = ApplicationTheme.Unknown;

        /// <summary>
        /// 当前应用程序导航样式
        /// </summary>
        [ObservableProperty]
        private NavigationViewPaneDisplayMode _currentApplicationNavigationStyle =
            NavigationViewPaneDisplayMode.Left;

        #endregion

        #region 重写方法

        /// <summary>
        /// 导航到页面时调用
        /// </summary>
        public override void OnNavigatedTo()
        {
            if (!_isInitialized)
            {
                InitializeViewModel();
            }
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 初始化视图模型
        /// </summary>
        private void InitializeViewModel()
        {
            CurrentApplicationTheme = ApplicationThemeManager.GetAppTheme();
            AppVersion = $"{GetAssemblyVersion()}";

            ApplicationThemeManager.Changed += OnThemeChanged;

            _isInitialized = true;
        }

        /// <summary>
        /// 获取程序集版本
        /// </summary>
        /// <returns>版本字符串</returns>
        private static string GetAssemblyVersion()
        {
            return Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// 主题更改事件处理
        /// </summary>
        /// <param name="currentApplicationTheme">当前应用程序主题</param>
        /// <param name="systemAccent">系统强调色</param>
        private void OnThemeChanged(ApplicationTheme currentApplicationTheme, Color systemAccent)
        {
            if (CurrentApplicationTheme != currentApplicationTheme)
            {
                CurrentApplicationTheme = currentApplicationTheme;
            }
        }

        #endregion

        #region 部分方法

        /// <summary>
        /// 当前应用程序主题更改时调用
        /// </summary>
        /// <param name="oldValue">旧值</param>
        /// <param name="newValue">新值</param>
        partial void OnCurrentApplicationThemeChanged(ApplicationTheme oldValue, ApplicationTheme newValue)
        {
            ApplicationThemeManager.Apply(newValue);
        }

        /// <summary>
        /// 当前应用程序导航样式更改时调用
        /// </summary>
        /// <param name="oldValue">旧值</param>
        /// <param name="newValue">新值</param>
        partial void OnCurrentApplicationNavigationStyleChanged(
            NavigationViewPaneDisplayMode oldValue,
            NavigationViewPaneDisplayMode newValue
        )
        {
            _ = _navigationService.SetPaneDisplayMode(newValue);
        }

        #endregion

    }
}
