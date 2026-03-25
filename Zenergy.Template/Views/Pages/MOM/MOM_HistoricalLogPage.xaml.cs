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
    /// MOM_HistoricalLogPage.xaml 的交互逻辑
    /// </summary>
    public partial class MOM_HistoricalLogPage : Page
    {
        private readonly MOM_HistoricalLogViewModel ViewModel;
        public MOM_HistoricalLogPage(MOM_HistoricalLogViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }
    }
}
