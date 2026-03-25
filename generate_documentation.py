# -*- coding: utf-8 -*-
"""
Zenergy WPF应用程序开发指南 - Word文档生成脚本
适用框架：.Net 8
使用方法：
1. 确保已安装python-docx库: pip install python-docx
2. 运行脚本: python generate_doc.py
3. 生成的文档将保存在当前目录下
"""

from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml.ns import qn


def set_chinese_font(run, font_name='宋体', font_size=12, bold=False):
    """设置中文字体"""
    run.font.name = font_name
    run._element.rPr.rFonts.set(qn('w:eastAsia'), font_name)
    run.font.size = Pt(font_size)
    run.font.bold = bold


def add_heading_zh(doc, text, level=1):
    """添加中文标题"""
    heading = doc.add_heading(level=level)
    run = heading.add_run(text)
    
    if level == 1:
        set_chinese_font(run, '黑体', 18, True)
        heading.alignment = WD_ALIGN_PARAGRAPH.CENTER
    elif level == 2:
        set_chinese_font(run, '黑体', 16, True)
    elif level == 3:
        set_chinese_font(run, '黑体', 14, True)
    else:
        set_chinese_font(run, '黑体', 12, True)
    
    return heading


def add_paragraph_zh(doc, text, bold=False, font_size=12, first_line_indent=0.5):
    """添加中文段落"""
    paragraph = doc.add_paragraph()
    paragraph.paragraph_format.first_line_indent = Inches(first_line_indent)
    run = paragraph.add_run(text)
    set_chinese_font(run, '宋体', font_size, bold)
    return paragraph


def add_code_block(doc, code_text, title=None):
    """添加代码块"""
    if title:
        p = doc.add_paragraph()
        run = p.add_run(title)
        set_chinese_font(run, '黑体', 11, True)
    
    # 添加代码段落
    code_para = doc.add_paragraph()
    code_para.paragraph_format.left_indent = Inches(0.3)
    code_para.paragraph_format.space_after = Pt(6)
    
    # 设置代码样式
    run = code_para.add_run(code_text)
    run.font.name = 'Consolas'
    run.font.size = Pt(10)
    run.font.color.rgb = RGBColor(0x00, 0x66, 0x33)
    
    return code_para


def add_table_zh(doc, headers, rows):
    """添加中文表格"""
    table = doc.add_table(rows=1, cols=len(headers))
    table.style = 'Light Grid Accent 1'
    
    # 设置表头
    hdr_cells = table.rows[0].cells
    for i, header in enumerate(headers):
        hdr_cells[i].text = header
        for paragraph in hdr_cells[i].paragraphs:
            for run in paragraph.runs:
                set_chinese_font(run, '黑体', 11, True)
    
    # 添加数据行
    for row_data in rows:
        row_cells = table.add_row().cells
        for i, cell_text in enumerate(row_data):
            row_cells[i].text = str(cell_text)
            for paragraph in row_cells[i].paragraphs:
                for run in paragraph.runs:
                    set_chinese_font(run, '宋体', 10)
    
    return table


def generate_document():
    """生成完整的Word文档"""
    doc = Document()
    
    # 设置文档默认字体
    style = doc.styles['Normal']
    style.font.name = '宋体'
    style._element.rPr.rFonts.set(qn('w:eastAsia'), '宋体')
    style.font.size = Pt(12)
    
    # ========== 封面 ==========
    title = doc.add_paragraph()
    title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = title.add_run('Zenergy WPF应用程序开发指南')
    set_chinese_font(run, '黑体', 26, True)
    
    # 添加空行
    for _ in range(3):
        doc.add_paragraph()
    
    # 版本信息
    info = doc.add_paragraph()
    info.alignment = WD_ALIGN_PARAGRAPH.CENTER
    run = info.add_run('文档版本: 1.0\n最后更新: 2026-03-02\n适用框架: .Net 8.0')
    set_chinese_font(run, '宋体', 14)
    
    # 分页
    doc.add_page_break()
    
    # ========== 目录 ==========
    add_heading_zh(doc, '目录', level=1)
    
    toc_items = [
        '1. 技术栈介绍',
        '2. 软件框架架构',
        '3. 详细框架结构',
        '4. StartUp机制详解',
        '5. 导航栏菜单导入与界面绑定',
        '6. 新建实体、View、ViewModel和服务注入',
        '7. 自定义控件的使用',
        '8. 行为和转换器的使用',
        '9. 框架编程指南',
        '10. 常见问题和解决方案',
        '附录A. 快速参考',
        '附录B. 代码模板',
    ]
    
    for item in toc_items:
        p = doc.add_paragraph(item, style='List Number')
        set_chinese_font(p.runs[0], '宋体', 12)
    
    doc.add_page_break()
    
    # ========== 1. 技术栈介绍 ==========
    add_heading_zh(doc, '1. 技术栈介绍', level=1)
    
    add_heading_zh(doc, '1.1 核心技术栈', level=2)
    add_paragraph_zh(doc, '• .NET 8.0 - 基础运行时环境')
    add_paragraph_zh(doc, '• WPF (Windows Presentation Foundation) - UI框架')
    add_paragraph_zh(doc, '• MVVM模式 - 架构设计模式')
    add_paragraph_zh(doc, '• C# 12.0 - 编程语言')
    
    add_heading_zh(doc, '1.2 主要NuGet包', level=2)
    
    headers = ['包名', '版本', '用途']
    rows = [
        ['WPF-UI', '4.2.0', '现代化UI控件库'],
        ['CommunityToolkit.Mvvm', '8.4.0', 'MVVM工具包'],
        ['FluentIcons.Wpf', '2.0.316', '图标库'],
        ['MaterialDesignThemes', '5.3.0', 'Material Design样式'],
        ['Panuon.WPF.UI', '1.3.0.2', 'WPF UI增强控件'],
        ['log4net', '3.2.0', '日志记录'],
        ['SqlSugar', '最新', 'ORM框架'],
        ['Microsoft.Extensions.DependencyInjection', '10.0.1', '依赖注入'],
        ['System.Waf.Wpf', '8.2.0', 'WPF应用框架'],
        ['Microsoft.Xaml.Behaviors.Wpf', '1.1.135', '行为支持'],
    ]
    add_table_zh(doc, headers, rows)
    
    doc.add_page_break()
    
    # ========== 2. 软件框架架构 ==========
    add_heading_zh(doc, '2. 软件框架架构', level=1)
    
    add_heading_zh(doc, '2.1 架构设计原则', level=2)
    add_paragraph_zh(doc, '本框架采用分层架构设计，遵循以下原则：')
    add_paragraph_zh(doc, '1. 关注点分离：UI、业务逻辑、数据访问分离')
    add_paragraph_zh(doc, '2. 依赖注入：通过DI容器管理对象生命周期')
    add_paragraph_zh(doc, '3. 约定优于配置：通过约定减少配置代码')
    add_paragraph_zh(doc, '4. 可扩展性：支持插件式开发')
    add_paragraph_zh(doc, '5. 代码复用：提取公共功能到核心库')
    
    add_heading_zh(doc, '2.2 架构层次', level=2)
    add_paragraph_zh(doc, '1. 表示层 (Presentation)：WPF界面、ViewModel')
    add_paragraph_zh(doc, '2. 业务逻辑层 (Business Logic)：服务、领域模型')
    add_paragraph_zh(doc, '3. 数据访问层 (Data Access)：仓储、数据操作')
    add_paragraph_zh(doc, '4. 基础设施层 (Infrastructure)：工具类、配置')
    
    add_heading_zh(doc, '2.3 ViewModel基类', level=2)
    add_code_block(doc, '''using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Ui.Abstractions.Controls;

namespace Zenergy.Core.Presentation;

/// <summary>
/// WPF ViewModel 基类
/// 提供导航支持和 MVVM 基础功能
/// </summary>
public abstract partial class ViewModel : ObservableObject, INavigationAware
{
    /// <summary>
    /// 导航到页面时调用
    /// </summary>
    public virtual void OnNavigatedTo() { }

    /// <summary>
    /// 从页面导航离开时调用
    /// </summary>
    public virtual void OnNavigatedFrom() { }
}''', 'ViewModel.cs')
    
    doc.add_page_break()
    
    # ========== 3. 详细框架结构 ==========
    add_heading_zh(doc, '3. 详细框架结构', level=1)
    
    add_heading_zh(doc, '3.1 项目结构', level=2)
    add_code_block(doc, '''Zenergy-Trae-2026-02-28/
├── Zenergy.App/                     # 应用程序入口
│   ├── App.xaml                     # 应用程序定义
│   ├── MainWindow.xaml              # 主窗口
│   └── bin/                         # 编译输出
├── Zenergy.Core/                    # 核心功能层
│   ├── Configuration/               # 配置管理
│   ├── Customattr/                  # 自定义特性
│   ├── Extensions/                  # 扩展方法
│   ├── Helpers/                     # 辅助类
│   ├── Services/                    # 服务接口和实现
│   ├── UserManage/                  # 用户管理
│   ├── Utilities/                   # 工具类
│   └── StartUp.cs                   # 核心启动配置
├── Zenergy.Core.Presentation/        # 表示层基础
│   ├── Controls/                    # 自定义控件
│   │   ├── DataGrid.xaml            # 增强DataGrid
│   │   ├── DateTimePicker.xaml      # 日期时间选择器
│   │   └── MDEComboBox.xaml         # 增强ComboBox
│   ├── Converters/                  # 转换器
│   │   ├── MathConverter.cs         # 数学运算转换器
│   │   ├── SymbolConverter.cs       # 图标转换器
│   │   └── TimeSpanConverter.cs     # 时间转换器
│   └── ViewModel.cs                 # ViewModel基类
├── Zenergy.Entity/                  # 实体层
│   ├── AttributeManager/            # 实体特性管理
│   └── DomainModels/                # 领域模型
│       ├── Core/                    # 核心模型
│       └── Sys/                     # 系统模型
├── Zenergy.Sys/                     # 系统层
│   ├── IRepositories/               # 仓储接口
│   ├── Repositories/                # 仓储实现
│   └── StartUp.cs                   # 系统启动配置
└── Zenergy.Template/                # 模板层
    ├── ViewModels/                  # 视图模型
    │   ├── Pages/                   # 页面ViewModel
    │   └── Windows/                 # 窗口ViewModel
    ├── Views/                       # 视图
    │   ├── Pages/                   # 页面
    │   └── Windows/                 # 窗口
    ├── Services/                    # 应用服务
    └── StartUp.cs                   # 应用启动配置''')
    
    add_heading_zh(doc, '3.2 核心组件关系', level=2)
    add_paragraph_zh(doc, '1. **ViewModel与View**：ViewModel通过INotifyPropertyChanged与View双向绑定')
    add_paragraph_zh(doc, '2. **ViewModel与Repository**：ViewModel通过构造函数注入Repository进行数据操作')
    add_paragraph_zh(doc, '3. **Repository与Entity**：Repository对Entity进行CRUD操作')
    add_paragraph_zh(doc, '4. **服务注入**：所有服务通过依赖注入容器管理生命周期')
    add_paragraph_zh(doc, '5. **导航系统**：基于WPF-UI的导航服务实现页面切换')
    
    doc.add_page_break()
    
    # ========== 4. StartUp机制详解 ==========
    add_heading_zh(doc, '4. StartUp机制详解', level=1)
    
    add_heading_zh(doc, '4.1 StartUp特性', level=2)
    add_code_block(doc, '''[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class StartUpAttribute : Attribute
{
    public int Order { get; }

    public StartUpAttribute(int order)
    {
        Order = order;
    }
}''')
    
    add_heading_zh(doc, '4.2 启动流程', level=2)
    add_paragraph_zh(doc, '1. **核心服务启动 (Order = 0)**：清理日志、注册核心服务')
    add_paragraph_zh(doc, '2. **数据服务启动 (Order = 1)**：注册仓储服务')
    add_paragraph_zh(doc, '3. **WPF服务启动 (Order = 2)**：注册UI服务、ViewModel、View')
    
    add_heading_zh(doc, '4.3 核心服务启动', level=2)
    add_code_block(doc, '''[StartUp(0)]
public static void AddCoreServices(this IServiceCollection services)
{
    // 清理过期日志文件
    LogCleaner.CleanExpiredLogFolders();
    
    // 注册核心服务
    services.RegisterCoreServices();
    
    // 注册用户上下文服务
    services.AddSingleton<UserContext>();
}''')
    
    add_heading_zh(doc, '4.4 数据服务启动', level=2)
    add_code_block(doc, '''[StartUp(1)]
public static void AddDataServices(this IServiceCollection services)
{
    services.GetServices();
}

static void GetServices(this IServiceCollection services)
{
    foreach (var assemblie in AppSetting.Assemblies)
    {
        foreach (Type t in assemblie.GetTypes().Where(t => 
            t.IsClass && !t.IsAbstract && t.BaseType != null &&
            t.BaseType.IsGenericType && 
            t.BaseType.GetGenericTypeDefinition() == typeof(JsonRepository<>)))
        {
            services.AddSingleton(t);
        }
    }
}''')
    
    add_heading_zh(doc, '4.5 WPF服务启动', level=2)
    add_code_block(doc, '''[StartUp(2)]
public static void AddWpfServices(this IServiceCollection services)
{
    // 应用程序宿主服务
    services.AddHostedService<ApplicationHostService>();
    
    // 窗口服务
    services.AddSingleton<IWindow, MainWindow>();
    services.AddSingleton<INavigationService, NavigationService>();
    services.AddSingleton<ISnackbarService, SnackbarService>();
    services.AddSingleton<IContentDialogService, ContentDialogService>();
    services.AddSingleton<WindowsProviderService>();
    
    // 注入ViewModel
    services.GetViewModelServices();
    
    // 注入界面View
    services.GetPagesServices();
}''')
    
    add_heading_zh(doc, '4.6 自动注入机制', level=2)
    add_code_block(doc, '''// ViewModel自动注入
static void GetViewModelServices(this IServiceCollection services)
{
    foreach (var assemblie in AppSetting.Assemblies)
    {
        foreach (Type t in assemblie.GetTypes().Where(t =>
                IsSubclassOfGeneric(t, typeof(Zenergy.Core.Presentation.ViewModel))))
        {
            services.AddSingleton(t);
        }
    }
}

// View自动注入
static void GetPagesServices(this IServiceCollection services)
{
    Assembly[] assemblies = AssemblyInspector.GetAllAssemblyInAssembly();
    foreach (var assemblie in assemblies)
    {
        foreach (Type t in assemblie.GetTypes().Where(t => t.GetInterfaces()
            .Any(i => i.IsGenericType && 
                     i.GetGenericTypeDefinition() == typeof(INavigableView<>)) || 
                     t.BaseType == typeof(Page)))
        {
            services.AddSingleton(t);
        }
    }
}''')
    
    doc.add_page_break()
    
    # ========== 5. 导航栏菜单导入与界面绑定 ==========
    add_heading_zh(doc, '5. 导航栏菜单导入与界面绑定', level=1)
    
    add_heading_zh(doc, '5.1 菜单数据结构', level=2)
    add_code_block(doc, '''{
  "Menu_Id": 1,
  "MenuName": "MOM管理",
  "ParentId": 0,
  "OrderNo": 1,
  "PageName": "Mes_ManagementPage",
  "Assembly": "Zenergy.Template",
  "Icon": "Settings24",
  "Enable": true,
  "IsDeleted": false
}''', 'Sys_Menu.json')
    
    add_heading_zh(doc, '5.2 菜单加载流程', level=2)
    add_code_block(doc, '''private void AuthManage(string operatorName)
{
    OperatorName = operatorName;
    RoleAuth = "无权限";
    MenuItems.Clear();
    MenuItems.Add(new NavigationViewItem("主页", SymbolRegular.Home24, typeof(DashboardPage)));
    
    var user = _userRepository.Find(x => x.UserName == operatorName).FirstOrDefault();
    if (user.IsNullOrEmpty())
    {
        MenuItems.Add(new NavigationViewItem("用户登录", SymbolRegular.Syringe24, typeof(Sys_LogInPage)));
        return;
    }
    
    RoleAuth = user.RoleName;
    List<string> roleAuths = _roleAuthRepository
        .Find(x => x.RoleName == user.RoleName)
        .ToList()
        .ConvertToStrings(x => x.MenuName);
    
    ObservableCollection<NavigationViewItem> navigationViewItems;
    if (user.RoleName == "管理员")
    {
        navigationViewItems = LoadNavigationBar(0, 
            _repository.Find(x => x.Enable && !x.IsDeleted)).item;
    }
    else
    {
        navigationViewItems = LoadNavigationBar(0, 
            _repository.Find(x => roleAuths.Contains(x.MenuName) && 
                                x.Enable && !x.IsDeleted)).item;
    }
    
    foreach (var n in navigationViewItems)
    {
        MenuItems.Add(n);
    }
}''', '权限验证')
    
    add_heading_zh(doc, '5.3 递归加载菜单', level=2)
    add_code_block(doc, '''private (ObservableCollection<Sys_Menu> sys_menu, 
          ObservableCollection<NavigationViewItem> item) 
    LoadNavigationBar(int index, ObservableCollection<Sys_Menu> sysMenus)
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
}''')
    
    add_heading_zh(doc, '5.4 菜单配置示例', level=2)
    add_paragraph_zh(doc, '**添加新菜单**：在Sys_Menu.json中添加：')
    add_code_block(doc, '''{
  "Menu_Id": 10,
  "MenuName": "设备监控",
  "ParentId": 1,
  "OrderNo": 5,
  "PageName": "DeviceMonitorPage",
  "Assembly": "Zenergy.Template",
  "Icon": "DeviceEq24",
  "Enable": true,
  "IsDeleted": false
}''')
    
    add_paragraph_zh(doc, '**角色权限配置**：在Sys_RoleAuth.json中配置：')
    add_code_block(doc, '''{
  "RoleName": "操作员",
  "MenuName": "设备监控",
  "Enable": true
}''')
    
    doc.add_page_break()
    
    # ========== 6. 新建实体、View、ViewModel和服务注入 ==========
    add_heading_zh(doc, '6. 新建实体、View、ViewModel和服务注入', level=1)
    
    add_heading_zh(doc, '6.1 创建实体类', level=2)
    add_code_block(doc, '''using Zenergy.Core.Customattr;
using Zenergy.Entity.DomainModels.Core;

namespace Zenergy.Entity.DomainModels.Sys
{
    [TableColumnName("sys_device")]
    public class Sys_Device : JsonEntityBase
    {
        [TableColumnName("device_id")]
        public int DeviceId { get; set; }

        [TableColumnName("device_name")]
        public string DeviceName { get; set; }

        [TableColumnName("device_type")]
        public string DeviceType { get; set; }

        [TableColumnName("ip_address")]
        public string IpAddress { get; set; }

        [TableColumnName("port")]
        public int Port { get; set; }

        [TableColumnName("is_active")]
        public bool IsActive { get; set; }
    }
}''')
    
    add_heading_zh(doc, '6.2 创建仓储接口', level=2)
    add_code_block(doc, '''using Zenergy.Core.Services.Interfaces;
using Zenergy.Entity.DomainModels.Sys;
using System.Collections.ObjectModel;

namespace Zenergy.Sys.IRepositories
{
    public interface ISys_DeviceRepository : IJsonRepository<Sys_Device>
    {
        ObservableCollection<Sys_Device> GetActiveDevices();
    }
}''')
    
    add_heading_zh(doc, '6.3 创建仓储实现', level=2)
    add_code_block(doc, '''using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Sys.IRepositories;
using Zenergy.Entity.DomainModels.Sys;
using System.Collections.ObjectModel;

namespace Zenergy.Sys.Repositories
{
    public class Sys_DeviceRepository : JsonRepository<Sys_Device>, ISys_DeviceRepository
    {
        public Sys_DeviceRepository(IJsonRepository<Sys_Device> repository) 
            : base(repository)
        {
        }

        public ObservableCollection<Sys_Device> GetActiveDevices()
        {
            return Find(x => x.IsActive && !x.IsDeleted);
        }
    }
}''')
    
    add_heading_zh(doc, '6.4 创建ViewModel', level=2)
    add_code_block(doc, '''using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Zenergy.Core.Presentation;
using Zenergy.Sys.IRepositories;
using Zenergy.Entity.DomainModels.Sys;

namespace Zenergy.Template.ViewModels.Pages
{
    public partial class DeviceMonitorViewModel : ViewModel
    {
        private readonly ISys_DeviceRepository _deviceRepository;

        [ObservableProperty]
        private ObservableCollection<Sys_Device> _devices = new ObservableCollection<Sys_Device>();

        [ObservableProperty]
        private Sys_Device _selectedDevice;

        [ObservableProperty]
        private bool _isLoading;

        public DeviceMonitorViewModel(ISys_DeviceRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        [RelayCommand]
        private void LoadData()
        {
            try
            {
                IsLoading = true;
                Devices = _deviceRepository.GetActiveDevices();
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void Connect()
        {
            if (SelectedDevice != null)
            {
                // 连接设备逻辑
            }
        }

        public override void OnNavigatedTo()
        {
            base.OnNavigatedTo();
            LoadData();
        }
    }
}''')
    
    add_heading_zh(doc, '6.5 创建View (XAML)', level=2)
    add_code_block(doc, '''<Page x:Class="Zenergy.Template.Views.Pages.DeviceMonitorPage"
      xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml"
      xmlns:controls="clr-namespace:Zenergy.Core.Presentation.Controls"
      mc:Ignorable="d">
    
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <!-- 工具栏 -->
        <StackPanel Grid.Row="0" Orientation="Horizontal" Margin="10">
            <ui:Button Content="刷新" Command="{Binding LoadDataCommand}" Margin="5"/>
            <ui:Button Content="连接" Command="{Binding ConnectCommand}" Margin="5"/>
        </StackPanel>

        <!-- 设备列表 -->
        <controls:EnhancedDataGrid Grid.Row="1" 
                                   ItemsSource="{Binding Devices}"
                                   SelectedItem="{Binding SelectedDevice}"
                                   AutoGenerateColumns="False">
            <controls:EnhancedDataGrid.Columns>
                <DataGridTextColumn Header="设备ID" Binding="{Binding DeviceId}" Width="100"/>
                <DataGridTextColumn Header="设备名称" Binding="{Binding DeviceName}" Width="200"/>
                <DataGridTextColumn Header="设备类型" Binding="{Binding DeviceType}" Width="150"/>
                <DataGridTextColumn Header="IP地址" Binding="{Binding IpAddress}" Width="150"/>
                <DataGridTextColumn Header="端口" Binding="{Binding Port}" Width="100"/>
                <DataGridCheckBoxColumn Header="状态" Binding="{Binding IsActive}" Width="80"/>
            </controls:EnhancedDataGrid.Columns>
        </controls:EnhancedDataGrid>
    </Grid>
</Page>''')
    
    add_heading_zh(doc, '6.6 创建View CodeBehind', level=2)
    add_code_block(doc, '''using Wpf.Ui.Abstractions.Controls;

namespace Zenergy.Template.Views.Pages
{
    public partial class DeviceMonitorPage : INavigableView<DeviceMonitorViewModel>
    {
        public DeviceMonitorViewModel ViewModel { get; }

        public DeviceMonitorPage(DeviceMonitorViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = ViewModel;
            InitializeComponent();
        }
    }
}''')
    
    add_heading_zh(doc, '6.7 服务自动注入', level=2)
    add_paragraph_zh(doc, '框架会自动识别并注入：')
    add_paragraph_zh(doc, '1. **ViewModel注入**：继承Zenergy.Core.Presentation.ViewModel的类')
    add_paragraph_zh(doc, '2. **View注入**：实现INavigableView<T>接口或继承Page的类')
    add_paragraph_zh(doc, '3. **Repository注入**：继承JsonRepository<T>的类')
    add_paragraph_zh(doc, '无需手动注册，框架会在启动时自动扫描并注入。')
    
    doc.add_page_break()
    
    # ========== 7. 自定义控件的使用 ==========
    add_heading_zh(doc, '7. 自定义控件的使用', level=1)
    
    add_heading_zh(doc, '7.1 EnhancedDataGrid控件', level=2)
    add_paragraph_zh(doc, '框架提供了一个增强的DataGrid控件，具有以下特性：')
    add_paragraph_zh(doc, '• 美化的样式设计')
    add_paragraph_zh(doc, '• 支持SymbolRegular图标列')
    add_paragraph_zh(doc, '• 自动列生成')
    add_paragraph_zh(doc, '• 友好的交互体验')
    
    add_code_block(doc, '''<controls:EnhancedDataGrid ItemsSource="{Binding Users}"
                          AutoGenerateColumns="True"
                          FontSize="16"
                          CanUserAddRows="True"
                          SelectionMode="Extended"/>''')
    
    add_heading_zh(doc, '7.2 MDEComboBox控件', level=2)
    add_paragraph_zh(doc, '自定义的下拉框控件，支持搜索和过滤功能。')
    add_code_block(doc, '''<controls:MDEComboBox ItemsSource="{Binding Roles}"
                     SelectedItem="{Binding SelectedRole}"
                     DisplayMemberPath="RoleName"
                     PlaceholderText="选择角色"/>''')
    
    add_heading_zh(doc, '7.3 DateTimePicker控件', level=2)
    add_paragraph_zh(doc, '自定义的日期时间选择器。')
    add_code_block(doc, '''<controls:DateTimePicker SelectedDateTime="{Binding SelectedDate}"
                          Format="yyyy-MM-dd HH:mm:ss"/>''')
    
    add_heading_zh(doc, '7.4 创建自定义控件', level=2)
    add_code_block(doc, '''<ui:Button x:Class="Zenergy.Core.Presentation.Controls.CustomButton"
           xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
           xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
           xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml">
    <ui:Button.Style>
        <Style TargetType="ui:Button">
            <Setter Property="Background" Value="#4874cb"/>
            <Setter Property="Foreground" Value="White"/>
            <Setter Property="Padding" Value="15,8"/>
            <Setter Property="FontSize" Value="14"/>
            <Setter Property="CornerRadius" Value="5"/>
        </Style>
    </ui:Button.Style>
</ui:Button>''')
    
    add_code_block(doc, '''using Wpf.Ui.Controls;

namespace Zenergy.Core.Presentation.Controls
{
    public partial class CustomButton : Button
    {
        public CustomButton()
        {
            InitializeComponent();
        }
    }
}''')
    
    doc.add_page_break()
    
    # ========== 8. 行为和转换器的使用 ==========
    add_heading_zh(doc, '8. 行为和转换器的使用', level=1)
    
    add_heading_zh(doc, '8.1 内置转换器', level=2)
    
    headers = ['转换器', '功能', '使用场景']
    rows = [
        ['SymbolIconConverter', '图标转换', '将字符串或枚举值转换为SymbolIcon'],
        ['MathConverter', '数学运算', '执行简单的数学运算'],
        ['TimeSpanConverter', '时间转换', '格式化TimeSpan值'],
        ['BoolToVisibilityConverter', '布尔值转可见性', '根据布尔值控制UI元素可见性'],
    ]
    add_table_zh(doc, headers, rows)
    
    add_heading_zh(doc, '8.2 使用内置转换器', level=2)
    add_code_block(doc, '''<Page.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="/Zenergy.Core.Presentation;component/Converters/Converters.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Page.Resources>

<!-- 使用转换器 -->
<TextBlock Text="{Binding IsActive, Converter={StaticResource BoolToVisibilityConverter}}"/>
<ui:SymbolIcon Symbol="{Binding IconName, Converter={StaticResource SymbolIconConverter}}"/>''')
    
    add_heading_zh(doc, '8.3 创建自定义转换器', level=2)
    add_code_block(doc, '''using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Zenergy.Template.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "正常" => new SolidColorBrush(Colors.Green),
                    "警告" => new SolidColorBrush(Colors.Orange),
                    "错误" => new SolidColorBrush(Colors.Red),
                    _ => new SolidColorBrush(Colors.Gray)
                };
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}''')
    
    add_heading_zh(doc, '8.4 使用行为', level=2)
    add_code_block(doc, '''xmlns:i="http://schemas.microsoft.com/xaml/behaviors"

<Button Content="点击我">
    <i:Interaction.Triggers>
        <i:EventTrigger EventName="Click">
            <i:CallMethodAction TargetObject="{Binding}" 
                               MethodName="OnButtonClick"/>
        </i:EventTrigger>
    </i:Interaction.Triggers>
</Button>

<TextBox Text="{Binding SearchText}">
    <i:Interaction.Behaviors>
        <i:DelayBehavior Delay="500"/>
    </i:Interaction.Behaviors>
</TextBox>''')
    
    doc.add_page_break()
    
    # ========== 9. 框架编程指南 ==========
    add_heading_zh(doc, '9. 框架编程指南', level=1)
    
    add_heading_zh(doc, '9.1 MVVM模式遵循', level=2)
    add_paragraph_zh(doc, '**ViewModel最佳实践**：')
    add_code_block(doc, '''public partial class SampleViewModel : ViewModel
{
    private readonly ISampleRepository _repository;

    [ObservableProperty]
    private string _title;

    [ObservableProperty]
    private ObservableCollection<Item> _items = new ObservableCollection<Item>();

    [ObservableProperty]
    private Item _selectedItem;

    public SampleViewModel(ISampleRepository repository)
    {
        _repository = repository;
    }

    [RelayCommand]
    private void LoadData()
    {
        Items = new ObservableCollection<Item>(_repository.GetAll());
    }

    [RelayCommand]
    private void Save()
    {
        if (SelectedItem != null)
        {
            _repository.Update(SelectedItem);
        }
    }

    public override void OnNavigatedTo()
    {
        base.OnNavigatedTo();
        LoadData();
    }
}''')
    
    add_heading_zh(doc, '9.2 依赖注入最佳实践', level=2)
    add_paragraph_zh(doc, '**构造函数注入**：')
    add_code_block(doc, '''public class MyViewModel : ViewModel
{
    private readonly IService1 _service1;
    private readonly IService2 _service2;

    public MyViewModel(IService1 service1, IService2 service2)
    {
        _service1 = service1;
        _service2 = service2;
    }
}''')
    
    add_paragraph_zh(doc, '**服务生命周期选择**：')
    add_paragraph_zh(doc, '• **Singleton**：单例，整个应用程序生命周期内只创建一次')
    add_paragraph_zh(doc, '• **Transient**：瞬态，每次请求都创建新实例')
    add_paragraph_zh(doc, '• **Scoped**：作用域，在特定作用域内共享实例')
    
    add_heading_zh(doc, '9.3 异步编程', level=2)
    add_code_block(doc, '''[RelayCommand]
private async Task LoadDataAsync()
{
    try
    {
        IsLoading = true;
        var data = await _repository.GetDataAsync();
        Items = new ObservableCollection<Item>(data);
    }
    catch (Exception ex)
    {
        _logService.LogError($"加载数据失败: {ex.Message}");
    }
    finally
    {
        IsLoading = false;
    }
}

public override async Task OnNavigatedToAsync()
{
    await base.OnNavigatedToAsync();
    await LoadDataAsync();
}''')
    
    add_heading_zh(doc, '9.4 错误处理', level=2)
    add_code_block(doc, '''[RelayCommand]
private void ExecuteCommand()
{
    try
    {
        // 业务逻辑
    }
    catch (Exception ex)
    {
        _logService.LogError($"执行命令失败: {ex.Message}");
        MsgHelper.ShowError($"操作失败: {ex.Message}");
    }
}''')
    
    add_heading_zh(doc, '9.5 日志记录', level=2)
    add_code_block(doc, '''public class MyViewModel : ViewModel
{
    private readonly ILogService _logService;

    public MyViewModel(ILogService logService)
    {
        _logService = logService;
    }

    private void DoSomething()
    {
        _logService.LogInfo("开始执行操作");
        
        try
        {
            // 业务逻辑
            _logService.LogInfo("操作完成");
        }
        catch (Exception ex)
        {
            _logService.LogError($"操作失败: {ex.Message}");
        }
    }
}''')
    
    add_heading_zh(doc, '9.6 数据绑定优化', level=2)
    add_code_block(doc, '''<!-- 使用UpdateSourceTrigger -->
<TextBox Text="{Binding SearchText, UpdateSourceTrigger=PropertyChanged}"/>

<!-- 使用延迟更新 -->
<TextBox Text="{Binding SearchText, UpdateSourceTrigger=LostFocus, Delay=500}"/>

<!-- 使用FallbackValue和TargetNullValue -->
<TextBlock Text="{Binding Value, FallbackValue='N/A', TargetNullValue='未设置'}"/>''')
    
    doc.add_page_break()
    
    # ========== 10. 常见问题和解决方案 ==========
    add_heading_zh(doc, '10. 常见问题和解决方案', level=1)
    
    add_heading_zh(doc, '10.1 导航问题', level=2)
    add_paragraph_zh(doc, '**问题**：页面无法导航', bold=True)
    add_paragraph_zh(doc, '**解决方案**：')
    add_paragraph_zh(doc, '1. 确保View实现了INavigableView<T>接口')
    add_paragraph_zh(doc, '2. 确保ViewModel继承自ViewModel基类')
    add_paragraph_zh(doc, '3. 检查菜单配置中的PageName和Assembly是否正确')
    add_paragraph_zh(doc, '4. 确认ViewModel和View已被正确注入')
    
    add_heading_zh(doc, '10.2 依赖注入问题', level=2)
    add_paragraph_zh(doc, '**问题**：服务无法注入', bold=True)
    add_paragraph_zh(doc, '**解决方案**：')
    add_paragraph_zh(doc, '1. 确保服务在StartUp中正确注册')
    add_paragraph_zh(doc, '2. 检查服务类型和接口是否匹配')
    add_paragraph_zh(doc, '3. 确认程序集被正确加载')
    add_paragraph_zh(doc, '4. 检查构造函数参数是否正确')
    
    add_heading_zh(doc, '10.3 数据绑定问题', level=2)
    add_paragraph_zh(doc, '**问题**：属性更新不生效', bold=True)
    add_paragraph_zh(doc, '**解决方案**：')
    add_code_block(doc, '''// 使用ObservableProperty
[ObservableProperty]
private string _myProperty;

// 或手动实现INotifyPropertyChanged
private string _myProperty;
public string MyProperty
{
    get => _myProperty;
    set
    {
        _myProperty = value;
        OnPropertyChanged();
    }
}''')
    
    add_heading_zh(doc, '10.4 性能优化', level=2)
    add_paragraph_zh(doc, '**问题**：大数据量时界面卡顿', bold=True)
    add_paragraph_zh(doc, '**解决方案**：')
    add_code_block(doc, '''<!-- 使用虚拟化 -->
<DataGrid VirtualizingPanel.IsVirtualizing="True"
          VirtualizingPanel.VirtualizationMode="Recycling"/>

<!-- 分页加载 -->
public async Task LoadPage(int pageIndex, int pageSize)
{
    var data = await _repository.GetPagedData(pageIndex, pageSize);
    Items.Clear();
    foreach (var item in data)
    {
        Items.Add(item);
    }
}

<!-- 异步加载 -->
[RelayCommand]
private async Task LoadDataAsync()
{
    await Task.Run(() =>
    {
        var data = _repository.GetAll();
        Dispatcher.Invoke(() =>
        {
            Items = new ObservableCollection<Item>(data);
        });
    });
}''')
    
    add_heading_zh(doc, '10.5 样式和主题', level=2)
    add_paragraph_zh(doc, '**问题**：自定义样式不生效', bold=True)
    add_paragraph_zh(doc, '**解决方案**：')
    add_code_block(doc, '''<!-- 在App.xaml中合并资源字典 -->
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="/Zenergy.Template;component/Resources/Styles/MOMStyle.xaml"/>
            <ResourceDictionary Source="/Zenergy.Template;component/Resources/Styles/SysStyle.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>''')
    
    doc.add_page_break()
    
    # ========== 附录A. 快速参考 ==========
    add_heading_zh(doc, '附录A. 快速参考', level=1)
    
    add_heading_zh(doc, 'A.1 常用SymbolRegular图标', level=2)
    headers = ['图标名称', '用途']
    rows = [
        ['Home24', '主页'],
        ['Settings24', '设置'],
        ['Person24', '用户'],
        ['Document24', '文档'],
        ['ChartMultiple24', '图表'],
        ['ArrowUp24', '上传/向上'],
        ['ArrowDown24', '下载/向下'],
        ['Search24', '搜索'],
        ['Add24', '添加'],
        ['Delete24', '删除'],
        ['DeviceEq24', '设备'],
        ['Alert24', '警告'],
        ['CheckCircle24', '成功'],
        ['ErrorCircle24', '错误'],
        ['Info24', '信息'],
    ]
    add_table_zh(doc, headers, rows)
    
    add_heading_zh(doc, 'A.2 常用转换器', level=2)
    headers = ['转换器', '功能']
    rows = [
        ['SymbolIconConverter', '图标转换'],
        ['MathConverter', '数学运算'],
        ['TimeSpanConverter', '时间转换'],
        ['BoolToVisibilityConverter', '布尔值转可见性'],
        ['NullToVisibilityConverter', '空值转可见性'],
        ['EnumToBooleanConverter', '枚举转布尔值'],
    ]
    add_table_zh(doc, headers, rows)
    
    add_heading_zh(doc, 'A.3 依赖注入生命周期', level=2)
    headers = ['生命周期', '描述', '适用场景']
    rows = [
        ['Singleton', '整个应用程序生命周期内只创建一次', '服务、仓储'],
        ['Scoped', '在特定作用域内共享实例', '请求相关服务'],
        ['Transient', '每次请求都创建新实例', '轻量级服务'],
    ]
    add_table_zh(doc, headers, rows)
    
    doc.add_page_break()
    
    # ========== 附录B. 代码模板 ==========
    add_heading_zh(doc, '附录B. 代码模板', level=1)
    
    add_heading_zh(doc, 'B.1 ViewModel模板', level=2)
    add_code_block(doc, '''using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Zenergy.Core.Presentation;

namespace Zenergy.Template.ViewModels.Pages
{
    public partial class YourPageViewModel : ViewModel
    {
        private readonly IYourRepository _repository;

        [ObservableProperty]
        private ObservableCollection<YourEntity> _items = new ObservableCollection<YourEntity>();

        [ObservableProperty]
        private YourEntity _selectedItem;

        [ObservableProperty]
        private bool _isLoading;

        public YourPageViewModel(IYourRepository repository)
        {
            _repository = repository;
        }

        [RelayCommand]
        private void LoadData()
        {
            try
            {
                IsLoading = true;
                Items = new ObservableCollection<YourEntity>(_repository.GetAll());
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private void Save()
        {
            if (SelectedItem != null)
            {
                _repository.Update(SelectedItem);
            }
        }

        public override void OnNavigatedTo()
        {
            base.OnNavigatedTo();
            LoadData();
        }
    }
}''')
    
    add_heading_zh(doc, 'B.2 Page模板', level=2)
    add_code_block(doc, '''<Page x:Class="Zenergy.Template.Views.Pages.YourPage"
      xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      xmlns:ui="http://schemas.lepo.co/wpfui/2022/xaml"
      xmlns:controls="clr-namespace:Zenergy.Core.Presentation.Controls"
      mc:Ignorable="d" 
      d:DesignHeight="450" d:DesignWidth="800">
    
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="auto"/>
            <RowDefinition Height="*"/>
        </Grid.RowDefinitions>

        <!-- 工具栏 -->
        <StackPanel Grid.Row="0" Orientation="Horizontal" Margin="10">
            <ui:Button Content="刷新" Command="{Binding LoadDataCommand}" Margin="5"/>
            <ui:Button Content="保存" Command="{Binding SaveCommand}" Margin="5"/>
        </StackPanel>

        <!-- 数据列表 -->
        <controls:EnhancedDataGrid Grid.Row="1" 
                                   ItemsSource="{Binding Items}"
                                   SelectedItem="{Binding SelectedItem}"/>
    </Grid>
</Page>''')
    
    add_heading_zh(doc, 'B.3 仓储接口模板', level=2)
    add_code_block(doc, '''using Zenergy.Core.Services.Interfaces;
using Zenergy.Entity.DomainModels.Sys;
using System.Collections.ObjectModel;

namespace Zenergy.Sys.IRepositories
{
    public interface IYourRepository : IJsonRepository<YourEntity>
    {
        // 自定义查询方法
        ObservableCollection<YourEntity> GetActiveItems();
    }
}''')
    
    add_heading_zh(doc, 'B.4 仓储实现模板', level=2)
    add_code_block(doc, '''using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Sys.IRepositories;
using Zenergy.Entity.DomainModels.Sys;
using System.Collections.ObjectModel;

namespace Zenergy.Sys.Repositories
{
    public class YourRepository : JsonRepository<YourEntity>, IYourRepository
    {
        public YourRepository(IJsonRepository<YourEntity> repository) 
            : base(repository)
        {
        }

        public ObservableCollection<YourEntity> GetActiveItems()
        {
            return Find(x => x.IsActive && !x.IsDeleted);
        }
    }
}''')
    
    # 保存文档
    output_path = 'Zenergy_WPF开发指南.docx'
    doc.save(output_path)
    print(f'文档已生成: {output_path}')
    print(f'文档包含以下章节:')
    print('- 技术栈介绍')
    print('- 软件框架架构')
    print('- 详细框架结构')
    print('- StartUp机制详解')
    print('- 导航栏菜单导入与界面绑定')
    print('- 新建实体、View、ViewModel和服务注入')
    print('- 自定义控件的使用')
    print('- 行为和转换器的使用')
    print('- 框架编程指南')
    print('- 常见问题和解决方案')
    print('- 附录（快速参考、代码模板）')


if __name__ == '__main__':
    generate_document()