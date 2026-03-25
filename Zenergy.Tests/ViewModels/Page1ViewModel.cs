using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf.Ui.Controls;
using Zenergy.Core.Presentation;

namespace Zenergy.Tests.ViewModels
{
    /// <summary>
    /// 页面1视图模型
    /// </summary>
    /// <remarks>
    /// 使用说明：
    /// 1. 继承 ViewModel
    /// 2. 在 View 中绑定变量必须使用特性 [ObservableProperty] 和 [RelayCommand]
    /// 3. DataContext 绑定 this
    /// </remarks>
    public partial class Page1ViewModel : ViewModel
    {
        #region 私有变量

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        public Page1ViewModel() : base()
        {
        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 当前图标
        /// </summary>
        [ObservableProperty]
        public SymbolRegular _currentSymbol = SymbolRegular.Home24;

        /// <summary>
        /// 图标名称
        /// </summary>
        [ObservableProperty]
        public string _iconName = "Home24";

        /// <summary>
        /// 文本
        /// </summary>
        [ObservableProperty]
        public string _text = "Home24";

        #endregion

        #region 公开方法

        #endregion

    }
}
