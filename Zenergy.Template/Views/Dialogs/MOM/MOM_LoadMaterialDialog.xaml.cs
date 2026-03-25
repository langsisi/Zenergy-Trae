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
using Zenergy.Template.Services.Contracts;
using Zenergy.Template.ViewModels.Pages;

namespace Zenergy.Template.Views.Dialogs.MOM
{
    /// <summary>
    /// MOM_LoadMaterialDialog.xaml 的交互逻辑
    /// </summary>
    public partial class MOM_LoadMaterialDialog : IWindow
    {
        public MOM_LoadMaterialViewModel ViewModel { get;  }
        public MOM_LoadMaterialDialog(MOM_LoadMaterialViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();
        }
    }
}
