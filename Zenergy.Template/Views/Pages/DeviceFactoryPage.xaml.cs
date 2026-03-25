using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Wpf.Ui.Abstractions.Controls;
using Zenergy.Template.ViewModels.Pages;

namespace Zenergy.Template.Views.Pages
{
    /// <summary>
    /// Page_Sys_Menu.xaml 的交互逻辑
    /// </summary>
    public partial class DeviceFactoryPage : INavigableView<DeviceDebugViewModel>
    {
        public DeviceDebugViewModel ViewModel { get; }

        public DeviceFactoryPage(DeviceDebugViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;
            InitializeComponent();
        }
    }
}
