using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Google.Protobuf;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Panuon.WPF;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Reactive.Linq;
using System.Reflection;
using System.Security.Cryptography.Xml;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Controls;
using Zenergy.Core.BaseProvider;
using Zenergy.Core.Presentation;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Services.Implementations.LogService;
using Zenergy.Core.Enums.Logging;
using Zenergy.Core.Extensions;
using Zenergy.Core.UserManage;
using Zenergy.Core.Utilities.Asm;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.Repositories;
using Zenergy.Template.Resources;
using Zenergy.Template.Utilities;
using Zenergy.Template.Views.Pages;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using Zenergy.Sys.IRepositories;

namespace Zenergy.Template.ViewModels.Windows
{
    /// <summary>
    /// 主窗口视图模型
    /// </summary>
    public partial class MainWindowViewModel : ViewModel
    {
        #region 私有变量

        private readonly ISys_MenuRepository _repository;
        private readonly ISys_RoleAuthRepository _roleAuthRepository;
        private readonly ILogService _logService;
        private readonly ISys_UserRepository _userRepository;
        private string _title = "正力新能";

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="localizer">本地化服务</param>
        /// <param name="logService">日志服务</param>
        /// <param name="repository">菜单仓储</param>
        /// <param name="roleAuthRepository">角色权限仓储</param>
        public MainWindowViewModel(IStringLocalizer<Translations> localizer, 
            ILogService logService,
            Sys_MenuRepository repository,
            Sys_RoleAuthRepository roleAuthRepository,
            Sys_UserRepository userRepository)
        {
            _roleAuthRepository = roleAuthRepository;
            _repository = repository;
            _logService = logService;
            _userRepository = userRepository;
            UserContext.LogInEvent += AuthManage;
            UserContext.LogOutEvent += OnLogOut;
            LogService.OnSystemLogEvent += (string message, LogLevel Level, Exception ex) =>
            {
                switch (Level)
                {
                    case LogLevel.Info:
                        MsgHelper.ShowInformation($"{message}");
                        break;
                    case LogLevel.Error:
                        MsgHelper.ShowError($"{message}");
                        break;
                    case LogLevel.Warn:
                        MsgHelper.ShowWarning($"{message}");
                        break;
                    default:
                        MsgHelper.ShowInformation($"{message}");
                        break;
                }

            };

        }

        /// <summary>
        /// 应用程序标题
        /// </summary>
        [ObservableProperty]
        private string _applicationTitle = "|   MDSV2.0";

        /// <summary>
        /// 操作员名称
        /// </summary>
        [ObservableProperty]
        private string _operatorName;
        /// <summary>
        /// 操作员名称
        /// </summary>
        [ObservableProperty]
        private string _roleAuth = "无权限";


        /// <summary>
        /// 是否显示关闭按钮
        /// </summary>
        [ObservableProperty]
        private bool _showClose = false;

        /// <summary>
        /// 底部菜单项
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<object> _footerMenuItems =
        [
            new NavigationViewItem("设置", SymbolRegular.Settings24, typeof(Sys_SettingsPage)),
        ];

        /// <summary>
        /// 主菜单项
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<object> _menuItems =
        [
            new NavigationViewItem("主页", SymbolRegular.Home24, typeof(DashboardPage)),
            new NavigationViewItemSeparator(),
            new NavigationViewItem("用户登录", SymbolRegular.Person16, typeof(Sys_LogInPage)),
        ];

        #endregion

        #region 私有方法

        /// <summary>
        /// 权限管理
        /// </summary>
        /// <param name="roleName">角色名称</param>
        private void AuthManage(string operatorName)
        {

            OperatorName = operatorName;
            RoleAuth = "无权限";
            MenuItems.Clear();
            MenuItems.Add(new NavigationViewItem("主页", SymbolRegular.Home24, typeof(DashboardPage)));
            MenuItems.Add(new NavigationViewItemSeparator());
            var user = _userRepository.Find(x => x.UserName == operatorName).FirstOrDefault();
            if (user.IsNullOrEmpty())
            {
                MenuItems.Add(new NavigationViewItem("用户登录", SymbolRegular.Syringe24, typeof(Sys_LogInPage)));
                ShowClose = false;
                return;
            }
                RoleAuth = user.RoleName;
            List<string> roleAuths = _roleAuthRepository
                .Find(x => x.RoleName == user.RoleName)
                .ToList()
                .ConvertToStrings(x => x.MenuName);
            ObservableCollection<NavigationViewItem> navigationViewItems;

#if DEBUG
            if (user.RoleName == "管理员")
            {
                navigationViewItems = LoadNavigationBar(0, _repository.Find(x => x.Enable && !x.IsDeleted)).item;
            }
            else
            {
                navigationViewItems = LoadNavigationBar(0, _repository.Find(x => roleAuths.Contains(x.MenuName) && x.Enable && !x.IsDeleted)).item;
            }
#endif

            if (roleAuths.Count() > 0 || user.RoleName == "管理员")
            {
#if RELEASE
                navigationViewItems = LoadNavigationBar(0, _repository.Find(x => roleAuth.Contains(x.MenuName) && x.Enable && !x.IsDeleted)).item;
#endif

                foreach (var n in navigationViewItems)
                {
                    MenuItems.Add(n);
                }
                ShowClose = true;
            }
            else
            {
                ShowClose = false;
                MenuItems.Add(new NavigationViewItem("用户登录", SymbolRegular.Syringe24, typeof(Sys_LogInPage)));
            }
        }

        /// <summary>
        /// 通过递归加载导航栏
        /// </summary>
        /// <param name="index">父类ID</param>
        /// <param name="sysMenus">菜单栏</param>
        /// <returns>剩余菜单和导航项</returns>
        private (ObservableCollection<Sys_Menu> sys_menu, ObservableCollection<NavigationViewItem> item) LoadNavigationBar(int index, ObservableCollection<Sys_Menu> sysMenus)
        {
            ObservableCollection<Sys_Menu> mainMenus = new ObservableCollection<Sys_Menu>(
                sysMenus.Where(x => x.ParentId == index).OrderBy(x => x.OrderNo));

            ObservableCollection<Sys_Menu> otherMenus = new ObservableCollection<Sys_Menu>(
                sysMenus.Where(x => x.ParentId != index).OrderBy(x => x.OrderNo));

            ObservableCollection<NavigationViewItem> navigationViewItem = new ObservableCollection<NavigationViewItem>();

            for (int i = 0; i < mainMenus.Count(); i++)
            {
                try
                {
                    Assembly[] assemblies = AssemblyInspector.GetAllAssemblyInAssembly();
                    Assembly assembly = assemblies.Where(x => x.FullName.Contains(mainMenus[i].Assembly))?.FirstOrDefault();
                    Type type = assembly?.GetTypes().Where(x => x.Name == mainMenus[i].PageName)?.FirstOrDefault();

                    navigationViewItem.Add(new NavigationViewItem
                    {
                        Foreground = new SolidColorBrush(Colors.White),
                        Content = mainMenus[i].MenuName,
                        Icon = new SymbolIcon
                        {
                            Symbol = mainMenus[i].Icon == null || mainMenus[i].Icon == ""
                                ? SymbolRegular.Empty
                                : (SymbolRegular)Enum.Parse(typeof(SymbolRegular), mainMenus[i].Icon)
                        },
                        MenuItemsSource = LoadNavigationBar(mainMenus[i].Menu_Id, otherMenus).item,
                        TargetPageType = type
                    });
                }
                catch
                {
                    _logService.LogSystemError($"{mainMenus[i].MenuName}导航栏加载失败！");
                }
            }

            return (otherMenus, navigationViewItem);
        }

        #endregion

        #region 公开方法

        /// <summary>
        /// 超时未操作，自动退出
        /// </summary>
        [RelayCommand]
        public void InactivityDetected()
        {
            AuthManage("");
        }

        /// <summary>
        /// 处理用户注销事件
        /// </summary>
        private void OnLogOut()
        {
            AuthManage("");
        }

        #endregion

    }
}
