using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Zenergy.Core.Presentation;
using Zenergy.Entity.DomainModels;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// 高级查询条件项
    /// </summary>
    public class SearchConditionItem
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string FieldName { get; set; }

        /// <summary>
        /// 字段显示名称
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// 操作符
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 搜索值
        /// </summary>
        public string SearchValue { get; set; }

        /// <summary>
        /// 字段类型
        /// </summary>
        public Type FieldType { get; set; }
    }

    /// <summary>
    /// 高级查询视图模型基类
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    public partial class AdvancedSearchViewModel<T> : ViewModel where T : JsonEntityBase
    {
        #region 公开属性

        /// <summary>
        /// 搜索字段列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<string> _searchFields = new ObservableCollection<string>();

        /// <summary>
        /// 操作符列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<string> _operators = new ObservableCollection<string>();

        /// <summary>
        /// 搜索条件列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<SearchConditionItem> _searchConditions = new ObservableCollection<SearchConditionItem>();

        /// <summary>
        /// 是否显示高级查询面板
        /// </summary>
        [ObservableProperty]
        private bool _isAdvancedSearchPanelVisible;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        public AdvancedSearchViewModel()
        {
            InitializeSearchFields();
            InitializeOperators();
            InitializeSearchConditions();
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 初始化搜索字段
        /// </summary>
        private void InitializeSearchFields()
        {
            // 使用反射获取T的属性
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                // 排除基类的属性
                if (property.DeclaringType == typeof(T))
                {
                    SearchFields.Add(property.Name);
                }
            }
        }

        /// <summary>
        /// 初始化操作符
        /// </summary>
        private void InitializeOperators()
        {
            Operators.Add("等于");
            Operators.Add("不等于");
            Operators.Add("包含");
            Operators.Add("不包含");
            Operators.Add("大于");
            Operators.Add("小于");
            Operators.Add("大于等于");
            Operators.Add("小于等于");
        }

        /// <summary>
        /// 初始化搜索条件
        /// </summary>
        private void InitializeSearchConditions()
        {
            // 获取T的所有属性
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                // 读取DataGridAttribute特性
                var dataGridAttribute = property.GetCustomAttribute(typeof(Zenergy.Entity.AttributeManager.DataGridAttribute)) as Zenergy.Entity.AttributeManager.DataGridAttribute;
                
                // 检查是否有DataGridAttribute且Display为false，如果是则跳过
                if (dataGridAttribute != null && !dataGridAttribute.Display)
                {
                    continue;
                }
                
                // 排除基类的属性
                if (property.DeclaringType == typeof(T))
                {
                    string displayName = dataGridAttribute?.ColumnName ?? property.Name;

                    SearchConditions.Add(new SearchConditionItem
                    {
                        FieldName = property.Name,
                        DisplayName = displayName,
                        Operator = Operators.FirstOrDefault(),
                        SearchValue = string.Empty,
                        FieldType = property.PropertyType
                    });
                }
            }
        }

        /// <summary>
        /// 执行高级查询
        /// </summary>
        /// <param name="allItems">所有项目</param>
        /// <returns>查询结果</returns>
        public ObservableCollection<T> ExecuteAdvancedSearch(ObservableCollection<T> allItems)
        {
            if (allItems == null || !allItems.Any())
            {
                return new ObservableCollection<T>();
            }

            var filteredItems = new List<T>();

            foreach (var item in allItems)
            {
                bool match = true;

                // 检查所有搜索条件
                foreach (var condition in SearchConditions)
                {
                    // 跳过空值条件
                    if (string.IsNullOrEmpty(condition.SearchValue))
                    {
                        continue;
                    }

                    // 使用反射获取属性值
                    var propertyInfo = typeof(T).GetProperty(condition.FieldName);
                    if (propertyInfo == null)
                    {
                        continue;
                    }

                    var propertyValue = propertyInfo.GetValue(item);
                    if (propertyValue == null)
                    {
                        match = false;
                        break;
                    }

                    // 检查条件是否匹配
                    if (!MatchCondition(propertyValue, condition.SearchValue, condition.Operator))
                    {
                        match = false;
                        break;
                    }
                }

                if (match)
                {
                    filteredItems.Add(item);
                }
            }

            return new ObservableCollection<T>(filteredItems);
        }

        /// <summary>
        /// 匹配条件
        /// </summary>
        /// <param name="propertyValue">属性值</param>
        /// <param name="searchValue">搜索值</param>
        /// <param name="operator">操作符</param>
        /// <returns>是否匹配</returns>
        private bool MatchCondition(object propertyValue, string searchValue, string @operator)
        {
            try
            {
                switch (@operator)
                {
                    case "等于":
                        return CompareValues(propertyValue, searchValue, (a, b) => a.Equals(b));
                    case "不等于":
                        return CompareValues(propertyValue, searchValue, (a, b) => !a.Equals(b));
                    case "包含":
                        return CompareValues(propertyValue, searchValue, (a, b) => a.ToString().Contains(b as string));
                    case "不包含":
                        return CompareValues(propertyValue, searchValue, (a, b) => !a.ToString().Contains(b as string));
                    case "大于":
                        return CompareValues(propertyValue, searchValue, (a, b) =>
                        {
                            var convertedA = ConvertValue(a.GetType(), a.ToString());
                            var convertedB = ConvertValue(a.GetType(), b as string);
                            return Comparer<object>.Default.Compare(convertedA, convertedB) > 0;
                        });
                    case "小于":
                        return CompareValues(propertyValue, searchValue, (a, b) =>
                        {
                            var convertedA = ConvertValue(a.GetType(), a.ToString());
                            var convertedB = ConvertValue(a.GetType(), b as string);
                            return Comparer<object>.Default.Compare(convertedA, convertedB) < 0;
                        });
                    case "大于等于":
                        return CompareValues(propertyValue, searchValue, (a, b) =>
                        {
                            var convertedA = ConvertValue(a.GetType(), a.ToString());
                            var convertedB = ConvertValue(a.GetType(), b as string);
                            return Comparer<object>.Default.Compare(convertedA, convertedB) >= 0;
                        });
                    case "小于等于":
                        return CompareValues(propertyValue, searchValue, (a, b) =>
                        {
                            var convertedA = ConvertValue(a.GetType(), a.ToString());
                            var convertedB = ConvertValue(a.GetType(), b as string);
                            return Comparer<object>.Default.Compare(convertedA, convertedB) <= 0;
                        });
                    default:
                        return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 比较值
        /// </summary>
        /// <param name="a">第一个值</param>
        /// <param name="b">第二个值</param>
        /// <param name="comparer">比较器</param>
        /// <returns>比较结果</returns>
        private bool CompareValues(object a, string b, Func<object, object, bool> comparer)
        {
            try
            {
                var convertedB = ConvertValue(a.GetType(), b);
                return comparer(a, convertedB);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 转换值类型
        /// </summary>
        /// <param name="targetType">目标类型</param>
        /// <param name="value">值</param>
        /// <returns>转换后的值</returns>
        private object ConvertValue(Type targetType, string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            if (targetType == typeof(bool))
            {
                return bool.Parse(value);
            }
            else if (targetType == typeof(int))
            {
                return int.Parse(value);
            }
            else if (targetType == typeof(double))
            {
                return double.Parse(value);
            }
            else if (targetType == typeof(decimal))
            {
                return decimal.Parse(value);
            }
            else if (targetType == typeof(DateTime))
            {
                return DateTime.Parse(value);
            }
            else
            {
                return value;
            }
        }

        #endregion

        #region 公开方法

        /// <summary>
        /// 切换高级查询面板可见性
        /// </summary>
        [RelayCommand]
        public void ToggleAdvancedSearchPanel()
        {
            IsAdvancedSearchPanelVisible = !IsAdvancedSearchPanelVisible;
        }

        /// <summary>
        /// 重置搜索条件
        /// </summary>
        [RelayCommand]
        public void ResetSearchConditions()
        {
            foreach (var condition in SearchConditions)
            {
                condition.Operator = Operators.FirstOrDefault();
                condition.SearchValue = string.Empty;
            }
        }

        #endregion
    }
}