using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaterialDesignThemes.Wpf;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Wpf.Ui;
using Zenergy.Core.BaseProvider;
using Zenergy.Core.Presentation;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.UserManage;
using Zenergy.Entity.DomainModels;
using Zenergy.Entity.DomainModels.MOM;
using Zenergy.Template.Utilities;
using Zenergy.Template.Views.Dialogs.MOM;
using Zenergy.Template.Views.Pages;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// MOM历史日志视图模型
    /// </summary>
    public partial class MOM_HomeExtremeScrollViewModel : ViewModel
    {
        #region 私有变量

        private readonly string _pageName;


        /// <summary>
        /// 上料
        /// </summary>
        /// <param name="obj">切换对象</param>
        [RelayCommand]
        private void LoadMaterial(object obj)
        {
            try
            {
                // 可以在这里处理传递过来的OrderBOM对象
                // var orderBOM = obj as OrderBOM;
                
                var dialog = new MOM_LoadMaterialDialog(new MOM_LoadMaterialViewModel());
                dialog.ShowDialog();
            }
            catch
            {
                MsgHelper.ShowError($"MOM_LoadMaterialDialog页面加载失败");
            }
        }

        /// <summary>
        /// 上料
        /// </summary>
        /// <param name="obj">切换对象</param>
        [RelayCommand]
        private void UnLoadMaterial(object obj)
        {
            try
            {
                // 可以在这里处理传递过来的OrderBOM对象
                // var orderBOM = obj as OrderBOM;

                var dialog = new MOM_LayingOffDialog(new MOM_LayingOffViewModel());
                dialog.ShowDialog();
            }
            catch
            {
                MessageBox.Show($"MOM_LoadMaterialDialog页面加载失败", "提示", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="navigationService">导航服务</param>
        public MOM_HomeExtremeScrollViewModel(INavigationService navigationService) : base()
        {
        }

        #endregion

        #region 公开属性



        #endregion

        #region 公开方法



        #endregion

    }
}
