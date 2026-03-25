
using Wpf.Ui.Abstractions.Controls;
using Zenergy.Tests.ViewModels;

namespace Zenergy.Tests.Views
{
    /// <summary>
    ///在使用Window或Page时的使用条件：
    /// 1.实现接口INavigableView<>
    ///2.赋值ViewModel
    ///3.DataContext绑定this;
    /// </summary>
    public partial class Page1 : INavigableView<Page1ViewModel>
    {

        public Page1ViewModel ViewModel { get; }
        public Page1(Page1ViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
        }


    }
}
