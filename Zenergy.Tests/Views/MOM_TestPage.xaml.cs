using System.Windows.Controls;
using Zenergy.Core.Presentation;
using Zenergy.Tests.ViewModels;

namespace Zenergy.Tests.Views
{
    /// <summary>
    /// MOM_TestPage.xaml 的交互逻辑
    /// </summary>
    public partial class MOM_TestPage : Page
    {

        public MOM_TestPage(MOM_TestViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}