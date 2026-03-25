using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Zenergy.Core.Presentation;
using Zenergy.Entity.DomainModels;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.Repositories;
using Zenergy.Template.Utilities;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// 用户管理视图模型
    /// </summary>
    public partial class Sys_UserViewModel : AdvancedSearchViewModel<Sys_User>
    {
        #region 私有变量

        private readonly Sys_UserRepository _repository;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="repository">用户仓储</param>
        public Sys_UserViewModel(Sys_UserRepository repository)
        {
            _repository = repository;
        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 用户数据集合
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Sys_User> _datas = new ObservableCollection<Sys_User>();

        /// <summary>
        /// 当前选中的用户数据
        /// </summary>
        [ObservableProperty]
        private Sys_User _data;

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
                MessageBox.Show("删除成功！");
            }
            catch
            {
                MessageBox.Show("删除失败！");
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
            MessageBox.Show("查询成功！");
        }

        /// <summary>
        /// 高级查询
        /// </summary>
        [RelayCommand]
        private void AdvancedSearch()
        {
            var allRoles = _repository.Find(x => 1 == 1);
            Datas = ExecuteAdvancedSearch(allRoles);
            MsgHelper.ShowInformation("高级查询成功！");
            // 执行查询后自动隐藏高级查询面板
            IsAdvancedSearchPanelVisible = false;
        }


        #endregion

    }
}
