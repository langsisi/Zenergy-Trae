using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Windows;
using Wpf.Ui;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Presentation;
using Zenergy.Core.Utilities;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.Repositories;
using Zenergy.Template.Utilities;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// 菜单管理视图模型
    /// </summary>
    public partial class Sys_MenuViewModel : AdvancedSearchViewModel<Sys_Menu>
    {
        #region 私有变量

        private readonly INavigationService _navigationService;
        private readonly Sys_MenuRepository _repository;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="navigationService">导航服务</param>
        /// <param name="repository">菜单仓储</param>
        public Sys_MenuViewModel(INavigationService navigationService, Sys_MenuRepository repository)
        {
            _navigationService = navigationService;
            _repository = repository;
        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 菜单数据集合
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Sys_Menu> _datas = new ObservableCollection<Sys_Menu>();

        /// <summary>
        /// 当前选中的菜单数据
        /// </summary>
        [ObservableProperty]
        private Sys_Menu _data;

        #endregion

        #region 公开方法

        /// <summary>
        /// 异步删除
        /// </summary>
        [RelayCommand]
        private async Task AsyncDel()
        {
            try
            {
                Datas = _repository.DeleteRange(Datas.Where(x => x.IsDeleted == true).ToList());
                MsgHelper.ShowInformation("删除成功！");
            }
            catch
            {
                MsgHelper.ShowError("删除失败！");
            }
        }

        /// <summary>
        /// 异步添加
        /// </summary>
        [RelayCommand]
        private async Task AsyncAdd()
        {
            await _repository.CreateAsync(Data);
            Datas = _repository.Find(x => 1 == 1);
            MessageBox.Show("新增成功！");
        }

        /// <summary>
        /// 异步编辑
        /// </summary>
        [RelayCommand]
        private async Task AsyncEdit()
        {
            _repository.Update(Data);
            Datas = _repository.Find(x => 1 == 1);
            MessageBox.Show("修改成功！");
        }

        /// <summary>
        /// 异步搜索
        /// </summary>
        [RelayCommand]
        private async Task AsyncSearch()
        {
            Datas = _repository.Find(x => 1 == 1);
            MsgHelper.ShowInformation("查询成功！");
        }

        /// <summary>
        /// 高级查询
        /// </summary>
        [RelayCommand]
        private void AdvancedSearch()
        {
            var allMenus = _repository.Find(x => 1 == 1);
            Datas = ExecuteAdvancedSearch(allMenus);
            MsgHelper.ShowInformation("高级查询成功！");
            // 执行查询后自动隐藏高级查询面板
            IsAdvancedSearchPanelVisible = false;
        }

        #endregion

    }
}
