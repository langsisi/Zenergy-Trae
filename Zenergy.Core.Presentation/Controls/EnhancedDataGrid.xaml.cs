using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Wpf.Ui.Controls;
using Zenergy.Core.Services.Interfaces;
using Zenergy.Core.Services.Implementations.Repository;
using Zenergy.Core.Configuration;
using Zenergy.Core.BaseProvider;
using Zenergy.Entity.AttributeManager;
using Zenergy.Core.Presentation.Converters;
using Binding = System.Windows.Data.Binding;
using CheckBox = System.Windows.Controls.CheckBox;
using ComboBox = System.Windows.Controls.ComboBox;
using DataGrid = Wpf.Ui.Controls.DataGrid;
using Grid = System.Windows.Controls.Grid;
using Orientation = System.Windows.Controls.Orientation;
using StackPanel = System.Windows.Controls.StackPanel;
using TextBlock = Wpf.Ui.Controls.TextBlock;
using TextBox = System.Windows.Controls.TextBox;
using DatePicker = System.Windows.Controls.DatePicker;

namespace Zenergy.Core.Presentation.Controls
{
    /// <summary>
    /// DataGride.xaml 的交互逻辑
    /// </summary>
    public partial class EnhancedDataGrid : DataGrid
    {
        #region 构造函数
        public EnhancedDataGrid()
        {
            InitializeComponent();
        }
        #endregion

        #region 依赖属性
        // 主附加属性
        public static readonly DependencyProperty EnableCNColumnNameProperty =
            DependencyProperty.Register(
            "EnableCNColumnName", typeof(bool), typeof(EnhancedDataGrid),
            new PropertyMetadata(false, OnEnableCNColumnNameChanged));

        // 列顺序附加属性
        public static readonly DependencyProperty ColumnDisplayOrderProperty = DependencyProperty.Register(
            "ColumnDisplayOrder", typeof(int?), typeof(EnhancedDataGrid), new PropertyMetadata(null));

        // 启用 DateTime 列处理
        public static readonly DependencyProperty EnableDateTimeColumnProperty = DependencyProperty.Register(
            "EnableDateTimeColumn", typeof(bool), typeof(EnhancedDataGrid), new PropertyMetadata(false));

        // 启用 DateTime 列处理
        public static readonly DependencyProperty EnableDropDownBoxColumnProperty = DependencyProperty.Register(
            "EnableDropDownBoxColumn", typeof(bool), typeof(EnhancedDataGrid), new PropertyMetadata(false));


        // 启用 SymbolRegular 列处理
        public static readonly DependencyProperty EnableSymbolRegularColumnProperty = DependencyProperty.Register(
            "EnableSymbolRegularColumn", typeof(bool), typeof(EnhancedDataGrid), new PropertyMetadata(false));

        // 自动清理属性（防止重复绑定）
        public static readonly DependencyProperty AutoCleanColumnsProperty = DependencyProperty.Register(
            "AutoCleanColumns", typeof(bool), typeof(EnhancedDataGrid), new PropertyMetadata(true));
        #endregion

        #region 附加属性 Get/Set 方法
        public static void SetEnableCNColumnName(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableCNColumnNameProperty, value);
        }

        public static bool GetEnableCNColumnName(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableCNColumnNameProperty);
        }

        public static void SetColumnDisplayOrder(DependencyObject obj, int? value)
        {
            obj.SetValue(ColumnDisplayOrderProperty, value);
        }

        public static int? GetColumnDisplayOrder(DependencyObject obj)
        {
            return (int?)obj.GetValue(ColumnDisplayOrderProperty);
        }

        public static void SetEnableDateTimeColumn(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableDateTimeColumnProperty, value);
        }

        public static bool GetEnableDateTimeColumn(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableDateTimeColumnProperty);
        }

        public static void SetEnableDropDownBoxColumn(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableDropDownBoxColumnProperty, value);
        }

        public static bool GetEnableDropDownBoxColumn(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableDropDownBoxColumnProperty);
        }


        public static void SetEnableSymbolRegularColumn(DependencyObject obj, bool value)
        {
            obj.SetValue(EnableSymbolRegularColumnProperty, value);
        }

        public static bool GetEnableSymbolRegularColumn(DependencyObject obj)
        {
            return (bool)obj.GetValue(EnableSymbolRegularColumnProperty);
        }

        public static void SetAutoCleanColumns(DependencyObject obj, bool value)
        {
            obj.SetValue(AutoCleanColumnsProperty, value);
        }

        public static bool GetAutoCleanColumns(DependencyObject obj)
        {
            return (bool)obj.GetValue(AutoCleanColumnsProperty);
        }
        #endregion

        #region 事件处理
        private static void OnEnableCNColumnNameChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not System.Windows.Controls.DataGrid dataGrid) return;
            dataGrid.AutoGeneratingColumn += OnDataGridAutoGeneratingColumn;
            dataGrid.Loaded += OnDataGridLoaded;
        }

        private static void OnDataGridLoaded(object sender, RoutedEventArgs e)
        {
            var dataGrid = sender as DataGrid;
            if (dataGrid == null) return;

            // 延迟执行，确保所有列都已生成
            dataGrid.Dispatcher.BeginInvoke(new Action(() =>
            {
                ReorderDataGridColumns(dataGrid);
            }), DispatcherPriority.Loaded);
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// 检查列是否已存在
        /// </summary>
        private static bool IsColumnExists(DataGrid dataGrid, string propertyName)
        {
            return dataGrid.Columns.Any(c => c.SortMemberPath == propertyName);
        }

        /// <summary>
        /// 创建基本的DataGridTemplateColumn
        /// </summary>
        private static DataGridTemplateColumn CreateBaseTemplateColumn(string header, string sortMemberPath, DataGridAttribute dataGridAttr)
        {
            var templateColumn = new DataGridTemplateColumn
            {
                Header = header,
                SortMemberPath = sortMemberPath,
                Width = DataGridLength.Auto,
            };
            ColumnDisplayOrder(dataGridAttr, templateColumn);
            return templateColumn;
        }

        /// <summary>
        /// 设置字体绑定
        /// </summary>
        private static void SetFontBindings(FrameworkElementFactory factory)
        {
            factory.SetBinding(
                TextBlock.FontSizeProperty,
                new Binding("FontSize")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridCell), 1),
                }
            );
            factory.SetBinding(
                TextBlock.FontFamilyProperty,
                new Binding("FontFamily")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridCell), 1)
                }
            );
        }
        #endregion

        #region AutoGeneratingColumn 主处理
        private static void OnDataGridAutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            //判断sender是否为DataGrid
            var dataGrid = sender as DataGrid;
            if (dataGrid == null) return;

            var propertyDescriptor = e.PropertyDescriptor as PropertyDescriptor;
            if (propertyDescriptor == null) return;
            //属性是否标注列格式特性
            var dataGridAttr = propertyDescriptor.Attributes.OfType<DataGridAttribute>().FirstOrDefault();

            // 1. 处理显示名称
            if (dataGridAttr != null)
            {
                e.Column.Header = dataGridAttr.ColumnName;
                if (dataGridAttr.Display == false)
                {
                    e.Cancel = true;
                    return;
                }
                // 使用附加属性存储 Order
                e.Column.IsReadOnly = dataGridAttr == null ? false : dataGridAttr.ReadOnly;
                SetColumnDisplayOrder(e.Column, dataGridAttr?.Order);

                bool enableDropDownBoxColumn = GetEnableDropDownBoxColumn(dataGrid);
                if (dataGridAttr.ColumnType != null && dataGridAttr.ColumnType.IsClass)
                {
                    CreateDropDownBoxColumn(dataGrid, e, propertyDescriptor, dataGridAttr);
                    return;
                }

                // 2. 检查是否启用 SymbolRegular 列功能
                bool enableSymbolRegularColumn = GetEnableSymbolRegularColumn(dataGrid);
                if (enableSymbolRegularColumn)
                {
                    var typeConverterAttr = propertyDescriptor.Attributes
                        .OfType<TypeConverterAttribute>()
                        .FirstOrDefault();

                    if (typeConverterAttr != null && typeConverterAttr.ConverterTypeName.Contains("SymbolRegular"))
                    {
                        CreateSymbolRegularColumn(dataGrid, e, propertyDescriptor, dataGridAttr);
                        return;
                    }

                    // 或者直接检查属性类型
                    var propertyType1 = propertyDescriptor.PropertyType;
                    if (propertyType1 == typeof(SymbolRegular) || propertyType1 == typeof(SymbolRegular?))
                    {
                        //e.Cancel = isdisplayAttr == null ? false : !isdisplayAttr.IsDisplay;
                        CreateSymbolRegularColumn(dataGrid, e, propertyDescriptor, dataGridAttr);
                        return;
                    }
                }
                //根据数据类型创建不同的列
                var propertyType = propertyDescriptor.PropertyType;
                // 2.检查是否启用时间列功能
                bool enableDateTimeColumn = GetEnableDateTimeColumn(dataGrid);
                if (enableDateTimeColumn)
                {

                    var isNullableDateTime = propertyType == typeof(DateTime?) || propertyType == typeof(Nullable<DateTime>);
                    var isDateTime = propertyType == typeof(DateTime) || isNullableDateTime;

                    e.Cancel = dataGridAttr.Display;
                    if (isDateTime)
                    {
                        e.Cancel = !dataGridAttr.Display;
                        // 创建日期时间列
                        CreateDateTimeColumn(dataGrid, e, propertyDescriptor, dataGridAttr, isNullableDateTime);
                    }
                    else if (propertyType == typeof(TimeSpan) || propertyType == typeof(TimeSpan?))
                    {

                        e.Cancel = dataGridAttr.Display;
                        // 创建时间列
                        CreateTimeColumn(dataGrid, e, propertyDescriptor, dataGridAttr);
                    }
                    var isText = propertyType == typeof(string) || propertyType == typeof(int);

                }
                if (propertyType == typeof(string) || propertyType == typeof(int))
                {
                    CreateTextColumn(dataGrid, e, propertyDescriptor, dataGridAttr, dataGridAttr == null ? false : dataGridAttr.ReadOnly);
                }
                if (propertyType == typeof(bool))
                {
                    CreateBoolColumn(dataGrid, e, propertyDescriptor, dataGridAttr);
                }
                if (!e.Cancel && e.Column is DataGridBoundColumn boundColumn)
                {
                    UpdateBindingForImmediateUpdate(boundColumn, propertyDescriptor, e.PropertyName);
                }
            }
        }


        // 添加一个新方法来更新绑定
        private static void UpdateBindingForImmediateUpdate(DataGridBoundColumn column, PropertyDescriptor propertyDescriptor, string propertyName)
        {
            if (column.Binding is Binding binding)
            {
                // 创建新的绑定，设置立即更新
                var newBinding = new Binding(propertyName)
                {
                    Path = binding.Path,
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,  // 关键设置
                    Converter = binding.Converter,
                    ConverterParameter = binding.ConverterParameter,
                    StringFormat = binding.StringFormat
                };

                column.Binding = newBinding;
            }
            else
            {
                // 如果没有绑定，创建一个新的
                var newBinding = new Binding(propertyName)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
                };

                column.Binding = newBinding;
            }
        }
        #endregion

        #region 列文本
        private static void CreateTextColumn(DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, PropertyDescriptor propertyDescriptor, DataGridAttribute? dataGridAttr, bool readOnly)
        {
            // 创建 DataGridTemplateColumn
            var templateColumn = CreateTemplateColumn(e.PropertyName, e.PropertyName, dataGridAttr);
            
            // 设置列宽度为自动，但最小宽度为100
            
            // 创建 CellTemplate（显示模式）
            var cellTemplate = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            
            // 添加字体绑定
            CreateFontBindings(textBlockFactory);
            textBlockFactory.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(TextBlock.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
            textBlockFactory.SetValue(TextBlock.TextTrimmingProperty, TextTrimming.CharacterEllipsis);
            textBlockFactory.SetValue(TextBlock.TextWrappingProperty, TextWrapping.NoWrap);
            
            // 绑定数据
            textBlockFactory.SetBinding(TextBlock.TextProperty, CreateBinding(e.PropertyName));
            cellTemplate.VisualTree = textBlockFactory;
            templateColumn.CellTemplate = cellTemplate;

            if (!readOnly)
            {
                // 创建编辑模板（TextBox）
                var cellEditingTemplate = new DataTemplate();
                var textBoxFactory = new FrameworkElementFactory(typeof(TextBox));
                
                // 设置 TextBox 占满整个列宽度，同时文字左对齐
                textBoxFactory.SetValue(TextBox.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Stretch);
                textBoxFactory.SetValue(TextBox.HorizontalContentAlignmentProperty, HorizontalAlignment.Left);
                textBoxFactory.SetValue(TextBox.VerticalAlignmentProperty, VerticalAlignment.Stretch);
                textBoxFactory.SetValue(TextBox.MarginProperty, new Thickness(0));
                textBoxFactory.SetValue(TextBox.PaddingProperty, new Thickness(4, 2, 4, 2));
                textBoxFactory.SetValue(TextBox.BorderThicknessProperty, new Thickness(1));
                textBoxFactory.SetValue(TextBox.MinWidthProperty, 0.0);
                
                // 绑定字体属性
                CreateFontBindings(textBoxFactory);
                
                // 绑定数据
                textBoxFactory.SetBinding(TextBox.TextProperty, CreateBinding(e.PropertyName));
                cellEditingTemplate.VisualTree = textBoxFactory;
                templateColumn.CellEditingTemplate = cellEditingTemplate;
            }

            // 添加到 DataGrid
            AddColumnToDataGrid(dataGrid, e, templateColumn);
        }

        #endregion

        private static void CreateBoolColumn(DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, PropertyDescriptor propertyDescriptor, DataGridAttribute? dataGridAttribute)
        {
            // 创建 DataGridTemplateColumn
            var templateColumn = CreateTemplateColumn(e.PropertyName, e.PropertyName, dataGridAttribute);
            
            // 创建 CellTemplate（显示模式）
            var cellTemplate = new DataTemplate();
            var checkBoxFactory = new FrameworkElementFactory(typeof(CheckBox));
            
            // 添加字体绑定
            CreateFontBindings(checkBoxFactory);
            checkBoxFactory.SetValue(CheckBox.VerticalAlignmentProperty, VerticalAlignment.Center);
            checkBoxFactory.SetValue(CheckBox.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
            
            // 绑定数据
            checkBoxFactory.SetBinding(CheckBox.IsCheckedProperty, CreateBinding(e.PropertyName));
            cellTemplate.VisualTree = checkBoxFactory;
            templateColumn.CellTemplate = cellTemplate;

            // 添加到 DataGrid
            AddColumnToDataGrid(dataGrid, e, templateColumn);
        }

        #region SymbolRegular 列处理
        private static void CreateSymbolRegularColumn(
            DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, PropertyDescriptor propertyDescriptor, DataGridAttribute DataGridAttribute)
        {
            // 检查是否已存在相同列
            if (dataGrid.Columns.Any(c => c.SortMemberPath == e.PropertyName))
            {
                e.Cancel = true;
                return;
            }
            e.Cancel = true;

            // 创建 DataGridTemplateColumn
            var templateColumn = new DataGridTemplateColumn
            {
                Header = DataGridAttribute?.ColumnName ?? e.PropertyName,
                SortMemberPath = e.PropertyName,
                Width = DataGridLength.Auto,
            };

            ColumnDisplayOrder(DataGridAttribute, templateColumn);
            // 创建显示模板 - 显示图标和枚举名称
            var cellTemplate = new DataTemplate { DataType = typeof(DataGridCell) };

            // 创建显示模板
            var cellTemplate1 = CreateSymbolRegularDisplayTemplate(e.PropertyName);
            templateColumn.CellTemplate = cellTemplate1;

            var stackPanelFactory = new FrameworkElementFactory(typeof(StackPanel));
            stackPanelFactory.SetValue(StackPanel.OrientationProperty, System.Windows.Controls.Orientation.Horizontal);
            stackPanelFactory.SetValue(StackPanel.VerticalAlignmentProperty, VerticalAlignment.Center);
            stackPanelFactory.SetValue(StackPanel.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
            stackPanelFactory.SetValue(StackPanel.MarginProperty, new Thickness(5));

            // 创建图标
            var symbolIconFactory = new FrameworkElementFactory(typeof(SymbolIcon));
            symbolIconFactory.SetValue(SymbolIcon.WidthProperty, 20.0);
            symbolIconFactory.SetValue(SymbolIcon.HeightProperty, 20.0);
            symbolIconFactory.SetValue(SymbolIcon.MarginProperty, new Thickness(0, 0, 5, 0));

            var symbolBinding = new Binding(e.PropertyName)
            {
                Mode = BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            symbolIconFactory.SetBinding(SymbolIcon.SymbolProperty, symbolBinding);

            // 创建文本显示枚举名称
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            var textBinding = new Binding(e.PropertyName)
            {
                Mode = BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                Converter = new SymbolRegularToStringConverter()
            };
            textBlockFactory.SetBinding(TextBlock.TextProperty, textBinding);

            stackPanelFactory.AppendChild(symbolIconFactory);
            stackPanelFactory.AppendChild(textBlockFactory);

            cellTemplate.VisualTree = stackPanelFactory;
            templateColumn.CellTemplate = cellTemplate;

            // 创建编辑模板 - 使用 ComboBox 选择枚举
            var cellEditingTemplate = new DataTemplate { DataType = typeof(DataGridCell) };

            var comboBoxFactory = new FrameworkElementFactory(typeof(ComboBox));
            comboBoxFactory.SetValue(ComboBox.VerticalAlignmentProperty, VerticalAlignment.Center);
            comboBoxFactory.SetValue(ComboBox.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Stretch);
            comboBoxFactory.SetValue(ComboBox.MarginProperty, new Thickness(5));

            // 设置 ItemsSource
            var allSymbols = GetAllSymbolRegularValues();
            comboBoxFactory.SetValue(ComboBox.ItemsSourceProperty, allSymbols);

            // 设置 ItemTemplate
            var itemTemplate = new DataTemplate();
            var itemStackPanel = new FrameworkElementFactory(typeof(StackPanel));
            itemStackPanel.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
            itemStackPanel.SetValue(StackPanel.VerticalAlignmentProperty, VerticalAlignment.Center);

            var itemIcon = new FrameworkElementFactory(typeof(SymbolIcon));
            itemIcon.SetValue(SymbolIcon.WidthProperty, 16.0);
            itemIcon.SetValue(SymbolIcon.HeightProperty, 16.0);
            itemIcon.SetValue(SymbolIcon.MarginProperty, new Thickness(0, 0, 5, 0));

            var iconBinding = new Binding(".");
            itemIcon.SetBinding(SymbolIcon.SymbolProperty, iconBinding);

            var itemText = new FrameworkElementFactory(typeof(TextBlock));
            itemText.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);

            var textBinding2 = new Binding(".") { Converter = new SymbolRegularToStringConverter() };
            itemText.SetBinding(TextBlock.TextProperty, textBinding2);

            itemStackPanel.AppendChild(itemIcon);
            itemStackPanel.AppendChild(itemText);

            itemTemplate.VisualTree = itemStackPanel;
            comboBoxFactory.SetValue(ComboBox.ItemTemplateProperty, itemTemplate);

            // 绑定到数据
            var valueBinding = new Binding(e.PropertyName)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            comboBoxFactory.SetBinding(ComboBox.SelectedValueProperty, valueBinding);

            cellEditingTemplate.VisualTree = comboBoxFactory;
            templateColumn.CellEditingTemplate = cellEditingTemplate;

            // 添加到 DataGrid
            dataGrid.Columns.Add(templateColumn);
        }
        #endregion

        #region SymbolRegular 列下拉框处理
        private static void CreateDropDownBoxColumn(
            DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, PropertyDescriptor propertyDescriptor, DataGridAttribute dataGridAttribute)
        {
            // 创建 DataGridTemplateColumn
            var templateColumn = CreateTemplateColumn(e.PropertyName, e.PropertyName, dataGridAttribute);
            templateColumn.Width = DataGridLength.Auto;
            templateColumn.IsReadOnly = false;
            
            // 创建 CellTemplate（显示模式）
            var cellTemplate = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetBinding(TextBlock.TextProperty, CreateBinding(e.PropertyName));
            cellTemplate.VisualTree = textBlockFactory;
            templateColumn.CellTemplate = cellTemplate;

            // 创建 CellEditingTemplate（编辑模式）
            var cellEditingTemplate = new DataTemplate();
            var comboBoxFactory = new FrameworkElementFactory(typeof(ComboBox));

            // 设置 ComboBox 属性
            comboBoxFactory.SetValue(ComboBox.ItemsSourceProperty, GetDropDownItemsForProperty(propertyDescriptor));
            comboBoxFactory.SetBinding(ComboBox.SelectedValueProperty, CreateBinding(e.PropertyName));
            cellEditingTemplate.VisualTree = comboBoxFactory;
            templateColumn.CellEditingTemplate = cellEditingTemplate;
            
            // 添加到 DataGrid
            AddColumnToDataGrid(dataGrid, e, templateColumn);
        }

        private static IEnumerable<string> GetDropDownItemsForProperty(PropertyDescriptor property)
        {
            var dataGridAttr = property.Attributes.OfType<DataGridAttribute>().FirstOrDefault();
            if (dataGridAttr != null && dataGridAttr.ColumnType != null)
            {
                try
                {
                    foreach (var assembly in AppSetting.Assemblies)
                    {
                        System.Type type = assembly.GetTypes().FirstOrDefault(t => !t.IsInterface && t.BaseType != null
                        && t.BaseType.IsGenericType
                        && t.BaseType.GetGenericTypeDefinition() == typeof(Zenergy.Core.Services.Implementations.Repository.JsonRepository<>
                        ) && t.BaseType.GetGenericArguments()[0] == dataGridAttr.ColumnType
                        );
                        if (type == null)
                        {
                            continue;
                        }
                        if (Provider.Host != null && Provider.Host.Services != null)
                        {
                            Object repository = Provider.Host.Services.GetService(type);
                            if (repository != null)
                            {
                                var findFieldMethod = type.GetMethod("FindField");
                                if (findFieldMethod != null)
                                {
                                    var result = findFieldMethod.Invoke(repository, new object[] { property.Name });
                                    if (result is List<string> stringList)
                                    {
                                        return stringList;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 记录异常但不影响程序运行
                    System.Diagnostics.Debug.WriteLine($"Error in GetDropDownItemsForProperty: {ex.Message}");
                }
            }
            return new List<string>(); // 返回空列表
        }
        #endregion

        #region SymbolRegular 列
        /// <summary>
        /// 创建 SymbolRegular 列
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        private static DataTemplate CreateSymbolRegularDisplayTemplate(string propertyName)
        {
            var dataTemplate = new DataTemplate();

            // 创建水平排列的 StackPanel
            var stackPanelFactory = new FrameworkElementFactory(typeof(StackPanel));
            stackPanelFactory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
            stackPanelFactory.SetValue(StackPanel.VerticalAlignmentProperty, VerticalAlignment.Center);
            stackPanelFactory.SetValue(StackPanel.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Left);
            stackPanelFactory.SetValue(StackPanel.MarginProperty, new Thickness(8, 4, 8, 4));

            // 创建图标
            var symbolIconFactory = new FrameworkElementFactory(typeof(SymbolIcon));
            symbolIconFactory.SetValue(SymbolIcon.WidthProperty, 20.0);
            symbolIconFactory.SetValue(SymbolIcon.HeightProperty, 20.0);
            symbolIconFactory.SetValue(SymbolIcon.MarginProperty, new Thickness(0, 0, 8, 0));
            symbolIconFactory.SetValue(SymbolIcon.ForegroundProperty, System.Windows.Media.Brushes.DodgerBlue);

            var symbolBinding = new Binding(propertyName)
            {
                Mode = BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            symbolIconFactory.SetBinding(SymbolIcon.SymbolProperty, symbolBinding);

            // 创建文本显示枚举名称
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(TextBlock.ForegroundProperty, System.Windows.Media.Brushes.Black);

            var textBinding = new Binding(propertyName)
            {
                Mode = BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                Converter = new SymbolRegularToStringConverter()
            };
            textBlockFactory.SetBinding(TextBlock.TextProperty, textBinding);

            // 组装
            stackPanelFactory.AppendChild(symbolIconFactory);
            stackPanelFactory.AppendChild(textBlockFactory);

            dataTemplate.VisualTree = stackPanelFactory;

            return dataTemplate;
        }
        #endregion


        #region 创建日期时间列
        private static void CreateDateTimeColumn(
            DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, PropertyDescriptor propertyDescriptor, DataGridAttribute dataGridAttr, bool isNullable)
        {
            // 再次检查是否已存在相同列
            if (dataGrid.Columns.Any(c => c.SortMemberPath == e.PropertyName))
            {
                e.Cancel = true;
                return;
            }
            e.Cancel = true;

            // 创建 DataGridTemplateColumn
            var templateColumn = new DataGridTemplateColumn
            {

                Header = dataGridAttr?.ColumnName ?? e.PropertyName,
                SortMemberPath = e.PropertyName,
                IsReadOnly = dataGridAttr?.ReadOnly ?? false
            };
            ColumnDisplayOrder(dataGridAttr, templateColumn);

            // 创建 CellTemplate（显示模式）
            var cellTemplate = new DataTemplate { DataType = typeof(DataGridCell) };

            // 创建显示控件
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            // 添加字体绑定
            textBlockFactory.SetBinding(
                TextBlock.FontSizeProperty,
                new Binding("FontSize")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridCell), 1)
                }
            );
            textBlockFactory.SetBinding(
                TextBlock.FontFamilyProperty,
                new Binding("FontFamily")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridCell), 1)
                }
            );

            textBlockFactory.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(TextBlock.MarginProperty, new Thickness(5));

            // 绑定到数据
            var binding = new Binding(e.PropertyName)
            {
                Mode = isNullable ? BindingMode.TwoWay : BindingMode.OneWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                StringFormat = "{0:yyyy-MM-dd HH:mm}"
            };
            textBlockFactory.SetBinding(TextBlock.TextProperty, binding);

            cellTemplate.VisualTree = textBlockFactory;
            templateColumn.CellTemplate = cellTemplate;

            // 只有当列不是只读时，才创建编辑模板
            if (!templateColumn.IsReadOnly)
            {
                // 创建 CellEditingTemplate（编辑模式）
                var cellEditingTemplate = new DataTemplate { DataType = typeof(DataGridCell) };
                var editStackPanelFactory = new FrameworkElementFactory(typeof(StackPanel));
                editStackPanelFactory.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
                editStackPanelFactory.SetValue(StackPanel.VerticalAlignmentProperty, VerticalAlignment.Center);
                editStackPanelFactory.SetValue(StackPanel.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
                editStackPanelFactory.SetValue(StackPanel.MarginProperty, new Thickness(5));

                // 创建 DatePicker for editing
                var editDatePickerFactory = new FrameworkElementFactory(typeof(DatePicker));
                editDatePickerFactory.SetValue(DatePicker.VerticalAlignmentProperty, VerticalAlignment.Center);
                editDatePickerFactory.SetValue(DatePicker.WidthProperty, 120.0);
                editDatePickerFactory.SetValue(DatePicker.SelectedDateFormatProperty, DatePickerFormat.Short);

                // 绑定日期部分
                var editDateBinding = new Binding(e.PropertyName)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                    Converter = new DateTimeToDateConverter(),
                    TargetNullValue = null
                };
                editDatePickerFactory.SetBinding(DatePicker.SelectedDateProperty, editDateBinding);

                // 创建时间选择器 for editing
                var editTimePickerFactory = CreateTimePicker(e.PropertyName, isNullable);

                // 添加到 StackPanel
                editStackPanelFactory.AppendChild(editDatePickerFactory);
                editStackPanelFactory.AppendChild(editTimePickerFactory);

                cellEditingTemplate.VisualTree = editStackPanelFactory;
                templateColumn.CellEditingTemplate = cellEditingTemplate;
            }

            // 添加到 DataGrid
            dataGrid.Columns.Add(templateColumn);

        }
        #endregion

        #region 加载下拉框图标
        private static List<SymbolRegular> GetAllSymbolRegularValues()
        {
            // 获取所有可用的 SymbolRegular 值
            // 注意：SymbolRegular 是 WPF-UI 的枚举，这里可能需要根据实际可用的值进行调整
            List<SymbolRegular> symbo = new List<SymbolRegular>();
            symbo.AddRange(new List<SymbolRegular>() {

SymbolRegular.Person24,          // 用户
SymbolRegular.People24,          // 用户组/团队
SymbolRegular.PersonAccounts24,  // 用户账户
SymbolRegular.ShieldKeyhole24,   // 权限/安全
SymbolRegular.PersonLock24,      // 用户锁定
SymbolRegular.Settings24,        // 系统设置
SymbolRegular.Toolbox24,        // 工具箱
SymbolRegular.Layer24,          // 层级/管理
SymbolRegular.Tag24,            // 标签/分类
SymbolRegular.Navigation24,     // 导航
SymbolRegular.List24,           // 列表
SymbolRegular.Apps24,           // 应用/功能
SymbolRegular.Home24,           // 首页/主页
SymbolRegular.DeviceEq24,       // 设备
SymbolRegular.HardDrive24,      // 硬盘/存储
SymbolRegular.Bug24,            // 调试/故障
SymbolRegular.Beaker24,         // 测试/实验
SymbolRegular.Toolbox24,        // 工具箱
SymbolRegular.Wrench24,         // 扳手/维修
SymbolRegular.Gauge24,          // 仪表/测量
SymbolRegular.Pulse24,          // 脉冲/信号
SymbolRegular.Target24,         // 目标/定位
SymbolRegular.ArrowSync24,      // 同步/协调
SymbolRegular.DataHistogram24,  // 数据直方图
SymbolRegular.ChartMultiple24,  // 多图表
SymbolRegular.DataTrending24,   // 数据趋势
SymbolRegular.Sparkle24,        // 闪烁/亮点
SymbolRegular.Warning24,        // 警告
SymbolRegular.Alert24,          // 报警
SymbolRegular.ErrorCircle24,    // 错误
SymbolRegular.Important24,      // 重要/紧急
SymbolRegular.Document24,       // 文档/日志
SymbolRegular.Notebook24,       // 笔记本/记录
SymbolRegular.History24,        // 历史记录
SymbolRegular.Clock24,          // 时钟/时间
SymbolRegular.CalendarClock24,  // 时间日历
SymbolRegular.Document24,       // 文档
SymbolRegular.Folder24,         // 文件夹
SymbolRegular.Save24,           // 保存
SymbolRegular.OpenFolder24,     // 打开文件夹
SymbolRegular.Code24,           // 代码/配置
SymbolRegular.Settings24,       // 设置
SymbolRegular.Layer24,          // 层级配置
SymbolRegular.TagMultiple24,    // 多标签配置
SymbolRegular.Add24,            // 添加
SymbolRegular.Edit24,           // 编辑
SymbolRegular.Delete24,         // 删除
SymbolRegular.Search24,         // 搜索
SymbolRegular.Filter24,         // 筛选
SymbolRegular.Play24,           // 播放/启动
SymbolRegular.Pause24,          // 暂停
SymbolRegular.Stop24,           // 停止
SymbolRegular.Record24,         // 记录
SymbolRegular.ArrowLeft24,      // 左箭头
SymbolRegular.ArrowRight24,     // 右箭头
SymbolRegular.ArrowUp24,        // 上箭头
SymbolRegular.ArrowDown24,      // 下箭头
SymbolRegular.ChevronRight24,   // 右chevron
SymbolRegular.Battery324,       // 电池
SymbolRegular.BatteryCharge24,  // 电池充电
SymbolRegular.BatterySaver24,   // 电池节能
SymbolRegular.BatteryWarning24, // 电池警告
SymbolRegular.Production24,     // 生产
SymbolRegular.Fire24,           // 防火/高温
SymbolRegular.Temperature24,    // 温度
SymbolRegular.Info24,           // 信息
SymbolRegular.Question24,       // 帮助/疑问
SymbolRegular.Comment24,        // 评论/备注
SymbolRegular.Lightbulb24,      // 提示/想法
SymbolRegular.Bookmark24,       // 书签/收藏
            });

            return symbo;
        }
        #endregion

        #region 加载时间选择器
        private static FrameworkElementFactory CreateTimePicker(string propertyName, bool isNullable)
        {
            // 创建 ComboBox 选择时间
            var timeComboFactory = new FrameworkElementFactory(typeof(ComboBox));
            timeComboFactory.SetValue(ComboBox.VerticalAlignmentProperty, VerticalAlignment.Center);
            timeComboFactory.SetValue(ComboBox.WidthProperty, 100.0);
            timeComboFactory.SetValue(ComboBox.MarginProperty, new Thickness(5, 0, 0, 0));

            // 绑定时间部分
            var timeBinding = new Binding(propertyName)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                Converter = new DateTimeToTimeConverter(),
                ConverterParameter = isNullable
            };
            timeComboFactory.SetBinding(ComboBox.SelectedItemProperty, timeBinding);

            // 创建时间列表（每15分钟一个选项）
            var timeItems = new List<string>();
            for (int hour = 0; hour < 24; hour++)
            {
                for (int minute = 0; minute < 60; minute += 15)
                {
                    timeItems.Add($"{hour:D2}:{minute:D2}");
                }
            }
            timeComboFactory.SetValue(ComboBox.ItemsSourceProperty, timeItems);

            // 添加下拉搜索功能
            //timeComboFactory.AddHandler(ComboBox.PreviewKeyDownEvent, new KeyEventHandler(OnTimeComboKeyDown));

            return timeComboFactory;
        }
        #endregion

        #region 时间列

        private static void CreateTimeColumn(
            DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, PropertyDescriptor propertyDescriptor, DataGridAttribute dataGridAttribute)
        {
            // 创建 DataGridTemplateColumn
            var templateColumn = CreateTemplateColumn(e.PropertyName, e.PropertyName, dataGridAttribute);
            
            // 创建显示模板
            var cellTemplate = new DataTemplate();
            var textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetValue(TextBlock.VerticalAlignmentProperty, VerticalAlignment.Center);
            textBlockFactory.SetValue(TextBlock.MarginProperty, new Thickness(5, 0, 5, 0));

            // 绑定数据，设置时间格式
            var binding = new Binding(e.PropertyName) { StringFormat = @"hh\:mm" };
            textBlockFactory.SetBinding(TextBlock.TextProperty, binding);
            cellTemplate.VisualTree = textBlockFactory;
            templateColumn.CellTemplate = cellTemplate;

            // 只有当列不是只读时，才创建编辑模板
            if (!templateColumn.IsReadOnly)
            {
                // 创建编辑模板
                var cellEditingTemplate = new DataTemplate();
                var timePickerFactory = CreateTimePicker(e.PropertyName, true);

                // 修改绑定为 TimeSpan
                var timeBinding = new Binding(e.PropertyName)
                {
                    Mode = BindingMode.TwoWay,
                    UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
                    Converter = new Zenergy.Core.Presentation.Converters.TimeSpanConverter()
                };
                timePickerFactory.SetBinding(ComboBox.SelectedItemProperty, timeBinding);
                cellEditingTemplate.VisualTree = timePickerFactory;
                templateColumn.CellEditingTemplate = cellEditingTemplate;
            }

            // 添加到 DataGrid
            AddColumnToDataGrid(dataGrid, e, templateColumn);
        }


        #endregion

        #region 订阅列

        private static void ReorderDataGridColumns(DataGrid dataGrid)
        {
            if (dataGrid.Columns.Count == 0) return;

            // 去重：基于SortMemberPath
            var seenPaths = new HashSet<string>();
            var columnsToRemove = new List<DataGridColumn>();

            foreach (var column in dataGrid.Columns)
            {
                if (!string.IsNullOrEmpty(column.SortMemberPath))
                {
                    if (seenPaths.Contains(column.SortMemberPath))
                    {
                        columnsToRemove.Add(column);
                    }
                    else
                    {
                        seenPaths.Add(column.SortMemberPath);
                    }
                }
            }

            // 移除重复列
            foreach (var column in columnsToRemove)
            {
                dataGrid.Columns.Remove(column);
            }

            // 使用附加属性获取 Order
            var orderedColumns = new List<(DataGridColumn Column, int Order)>();
            var unorderedColumns = new List<DataGridColumn>();

            foreach (var column in dataGrid.Columns)
            {
                var order = GetColumnDisplayOrder(column);
                if (order.HasValue)
                {
                    orderedColumns.Add((column, order.Value));
                }
                else
                {
                    unorderedColumns.Add(column);
                }
            }

            // 按Order值排序
            orderedColumns = orderedColumns.OrderBy(x => x.Order).ToList();

            // 先清空列集合
            var tempColumns = new List<DataGridColumn>(dataGrid.Columns);
            dataGrid.Columns.Clear();

            // 先添加有Order的列（已排序）
            foreach (var (column, _) in orderedColumns)
            {
                dataGrid.Columns.Add(column);
            }

            // 再添加无Order的列
            foreach (var column in unorderedColumns)
            {
                dataGrid.Columns.Add(column);
            }
        }

        #endregion

        #region 通用辅助方法
        /// <summary>
        /// 创建基本的DataGridTemplateColumn
        /// </summary>
        private static DataGridTemplateColumn CreateTemplateColumn(string header, string sortMemberPath, DataGridAttribute? dataGridAttribute)
        {
            var templateColumn = new DataGridTemplateColumn
            {
                Header = dataGridAttribute?.ColumnName ?? header,
                SortMemberPath = sortMemberPath,
                IsReadOnly = dataGridAttribute?.ReadOnly ?? false
            };
            if (dataGridAttribute != null)
            {
                ColumnDisplayOrder(dataGridAttribute, templateColumn);
            }
            return templateColumn;
        }

        /// <summary>
        /// 为控件添加字体绑定
        /// </summary>
        private static void CreateFontBindings(FrameworkElementFactory factory)
        {
            // 添加字体大小绑定
            factory.SetBinding(
                TextBlock.FontSizeProperty,
                new Binding("FontSize")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridCell), 1),
                }
            );
            // 添加字体系列绑定
            factory.SetBinding(
                TextBlock.FontFamilyProperty,
                new Binding("FontFamily")
                {
                    RelativeSource = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(DataGridCell), 1)
                }
            );
        }

        /// <summary>
        /// 创建通用的绑定
        /// </summary>
        private static Binding CreateBinding(string propertyName, BindingMode mode = BindingMode.TwoWay, UpdateSourceTrigger trigger = UpdateSourceTrigger.PropertyChanged, IValueConverter converter = null)
        {
            var binding = new Binding(propertyName)
            {
                Mode = mode,
                UpdateSourceTrigger = trigger
            };
            if (converter != null)
            {
                binding.Converter = converter;
            }
            return binding;
        }

        /// <summary>
        /// 检查并添加列到DataGrid，避免重复
        /// </summary>
        private static bool AddColumnToDataGrid(DataGrid dataGrid, DataGridAutoGeneratingColumnEventArgs e, DataGridTemplateColumn column)
        {
            // 检查是否已存在相同列
            if (dataGrid.Columns.Any(c => c.SortMemberPath == e.PropertyName))
            {
                e.Cancel = true;
                return false;
            }
            e.Cancel = true;
            dataGrid.Columns.Add(column);
            return true;
        }
        #endregion

        #region 列排序
        private static void ColumnDisplayOrder(DataGridAttribute? dataGridAttr, DataGridTemplateColumn templateColumn)
        {
            if (dataGridAttr != null)
            {
                SetColumnDisplayOrder(templateColumn, dataGridAttr.Order);
            }
        }
        #endregion
    }
}