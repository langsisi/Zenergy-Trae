using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Wpf.Ui.Abstractions.Controls;
using Zenergy.Template.ViewModels.Pages;

namespace Zenergy.Template.Views.Pages
{
    /// <summary>
    /// Sys_UserPage.xaml 的交互逻辑
    /// </summary>
    public partial class Sys_LogInPage : INavigableView<Sys_LogInViewModel>
    {
        public Sys_LogInViewModel ViewModel { get; }
        public Sys_LogInPage(Sys_LogInViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = this;
            InitializeComponent();
        }
    }
}
