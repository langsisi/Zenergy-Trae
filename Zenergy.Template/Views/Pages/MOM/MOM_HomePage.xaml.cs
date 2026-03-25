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
using Zenergy.Entity.DomainModels.MOM;

namespace Zenergy.Template.Views.Pages
{
    /// <summary>
    /// DashboardPage.xaml 的交互逻辑
    /// </summary>
    public partial class MOM_HomePage : INavigableView<MOM_HomeViewModel>
    {

        public MOM_HomeViewModel ViewModel { get; }
        public MOM_HomePage(MOM_HomeViewModel viewModel)
        {
            InitializeComponent();
            ViewModel = viewModel;
            DataContext = this;
            InitializeOrderBOMData();
            InitializeCurrentLoadBatchData();
        }

        private void InitializeOrderBOMData()
        {
            // 模拟数据
            var bomList = new List<OrderBOM>
            {
                new OrderBOM { Id = 1, MaterialCode = "MAT001", MaterialName = "正极材料", TheoreticalQuantity = 100, Unit = "kg", AlternativeMaterialFlag = "N" },
                new OrderBOM { Id = 2, MaterialCode = "MAT002", MaterialName = "负极材料", TheoreticalQuantity = 80, Unit = "kg", AlternativeMaterialFlag = "N" },
                new OrderBOM { Id = 3, MaterialCode = "MAT003", MaterialName = "电解液", TheoreticalQuantity = 50, Unit = "L", AlternativeMaterialFlag = "Y" },
                new OrderBOM { Id = 4, MaterialCode = "MAT004", MaterialName = "隔膜", TheoreticalQuantity = 200, Unit = "m²", AlternativeMaterialFlag = "N" }
            };
            OrderBOMGrid.ItemsSource = bomList;
        }

        private void InitializeCurrentLoadBatchData()
        {
            // 模拟数据
            var batchList = new List<CurrentLoadBatch>
            {
                new CurrentLoadBatch { Id = 1, MaterialCode = "MAT001", MaterialName = "正极材料", MaterialTypeCode = "001", MaterialLabel = "LABEL001", LoadingMechanism = "A轴", CurrentRemainingQuantity = 50, Unit = "kg" },
                new CurrentLoadBatch { Id = 2, MaterialCode = "MAT002", MaterialName = "负极材料", MaterialTypeCode = "002", MaterialLabel = "LABEL002", LoadingMechanism = "B轴", CurrentRemainingQuantity = 40, Unit = "kg" },
                new CurrentLoadBatch { Id = 3, MaterialCode = "MAT003", MaterialName = "电解液", MaterialTypeCode = "003", MaterialLabel = "LABEL003", LoadingMechanism = "C轴", CurrentRemainingQuantity = 25, Unit = "L" }
            };
            CurrentLoadBatchGrid.ItemsSource = batchList;
        }

        private void FeedButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var item = button.DataContext as OrderBOM;
                if (item != null)
                {
                    MessageBox.Show($"上料: {item.MaterialName}");
                }
            }
        }

        private void UnloadButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var item = button.DataContext as OrderBOM;
                if (item != null)
                {
                    MessageBox.Show($"下料: {item.MaterialName}");
                }
            }
        }

        private void UnloadBatchButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                var item = button.DataContext as CurrentLoadBatch;
                if (item != null)
                {
                    MessageBox.Show($"下料: {item.MaterialName}");
                }
            }
        }
    }
}
