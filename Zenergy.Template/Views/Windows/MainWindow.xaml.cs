using MaterialDesignThemes.Wpf;
using NetTaste;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Wpf.Ui;
using Wpf.Ui.Controls;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.UserManage;
using Zenergy.Template.Services.Contracts;
using Zenergy.Template.Utilities;
using Zenergy.Template.ViewModels.Windows;
using Zenergy.Template.Views.Pages;
using MessageBoxResult = System.Windows.MessageBoxResult;

namespace Zenergy.Template.Views.Windows
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : IWindow
    {
        private ILogService _logger { get; set; }
        public MainWindow(MainWindowViewModel viewModel,
            INavigationService navigationService,
        IServiceProvider serviceProvider,
        ISnackbarService snackbarService,
        IContentDialogService contentDialogService, ILogService logger)
        {
            Wpf.Ui.Appearance.SystemThemeWatcher.Watch(this);
            ViewModel = viewModel;
            _logger = logger;
            DataContext = this;
            InitializeComponent();
            snackbarService.SetSnackbarPresenter(SnackbarPresenter);
            navigationService.SetNavigationControl(NavigationView);
            this.Closing += MainWindow_Closing;
            this.Loaded += MainWindow_Loaded;
        }
        
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // 禁用NavigationView内部Frame的滚动行为
            DisableNavigationViewScrolling();
        }
        
        private void DisableNavigationViewScrolling()
        {
            // 查找NavigationView内部的Frame
            var frame = FindVisualChild<Frame>(NavigationView);
            if (frame != null)
            {
                // 为Frame添加ScrollViewer属性来禁用滚动
                ScrollViewer.SetVerticalScrollBarVisibility(frame, ScrollBarVisibility.Disabled);
                ScrollViewer.SetHorizontalScrollBarVisibility(frame, ScrollBarVisibility.Disabled);
            }
        }
        
        private T FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T t) return t;
                var result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }
        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            if (UserContext.UserInfo == null || UserContext.UserInfo?.RoleName == "" || UserContext.UserInfo?.RoleName == "无权限")
            {
                // 取消关闭操作
                e.Cancel = true;
                MsgHelper.ShowInformation("未登录，请先登录");
            }
            else
            {
                if (MsgHelper.ShowInformation("确认退出？")!= MessageBoxResult.OK)
                {
                    // 取消关闭操作
                    e.Cancel = true;
                }
            }
        
        }



        public MainWindowViewModel ViewModel { get; }
        private void OnNavigationSelectionChanged(Wpf.Ui.Controls.NavigationView sender, RoutedEventArgs args)
        {
            if (sender is not Wpf.Ui.Controls.NavigationView navigationView)
            {
                return;
            }
            NavigationView.SetCurrentValue(
                Wpf.Ui.Controls.NavigationView.HeaderVisibilityProperty,
                navigationView.SelectedItem?.TargetPageType != typeof(DashboardPage)
                    ? Visibility.Visible
                    : Visibility.Collapsed
            );


        }


        private void NavigationView_OnPaneOpened(NavigationView sender, RoutedEventArgs args)
        {
            if (_isPaneOpenedOrClosedFromCode)
            {
                return;
            }

            _isUserClosedPane = false;
        }

        private void NavigationView_OnPaneClosed(NavigationView sender, RoutedEventArgs args)
        {
            if (_isPaneOpenedOrClosedFromCode)
            {
                return;
            }

            _isUserClosedPane = true;
        }
        private bool _isUserClosedPane;
        private bool _isPaneOpenedOrClosedFromCode;
        private void MainWindow_OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (_isUserClosedPane)
            {
                return;
            }

            _isPaneOpenedOrClosedFromCode = true;
            NavigationView.SetCurrentValue(NavigationView.IsPaneOpenProperty, e.NewSize.Width > 1200);
            _isPaneOpenedOrClosedFromCode = false;
        }


    }
}
