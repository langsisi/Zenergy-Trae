using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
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

namespace Zenergy.Core.Presentation.Controls
{
    /// <summary>
    /// DateTimePicker.xaml 的交互逻辑
    /// </summary>
    public partial class DateTimePicker : System.Windows.Controls.UserControl, INotifyPropertyChanged
    {
        #region 依赖属性

        public static readonly DependencyProperty SelectedDateTimeProperty =
            DependencyProperty.Register("SelectedDateTime", typeof(DateTime?), typeof(DateTimePicker),
                new FrameworkPropertyMetadata(null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                    OnSelectedDateTimeChanged));

        public static readonly DependencyProperty WatermarkProperty =
            DependencyProperty.Register("Watermark", typeof(string), typeof(DateTimePicker),
                new PropertyMetadata("选择日期时间..."));

        public static readonly DependencyProperty IsReadOnlyProperty =
            DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(DateTimePicker),
                new PropertyMetadata(false));

        public static readonly DependencyProperty Is24HourFormatProperty =
            DependencyProperty.Register("Is24HourFormat", typeof(bool), typeof(DateTimePicker),
                new PropertyMetadata(false, OnTimeFormatChanged));

        public static readonly DependencyProperty MinDateProperty =
            DependencyProperty.Register("MinDate", typeof(DateTime), typeof(DateTimePicker),
                new PropertyMetadata(DateTime.MinValue));

        public static readonly DependencyProperty MaxDateProperty =
            DependencyProperty.Register("MaxDate", typeof(DateTime), typeof(DateTimePicker),
                new PropertyMetadata(DateTime.MaxValue));

        public static readonly DependencyProperty SelectedDateProperty =
            DependencyProperty.Register("SelectedDate", typeof(DateTime?), typeof(DateTimePicker),
                new PropertyMetadata(null, OnSelectedDateChanged));

        public static readonly DependencyProperty DisplayDateProperty =
            DependencyProperty.Register("DisplayDate", typeof(DateTime), typeof(DateTimePicker),
                new PropertyMetadata(DateTime.Today));

        public static readonly DependencyProperty BorderBrushProperty =
            DependencyProperty.Register("BorderBrush", typeof(System.Windows.Media.Brush), typeof(DateTimePicker),
                new PropertyMetadata(Brushes.LightGray));

        public static readonly DependencyProperty DateFormatProperty =
            DependencyProperty.Register("DateFormat", typeof(string), typeof(DateTimePicker),
                new PropertyMetadata("yyyy-MM-dd HH:mm", OnDateFormatChanged));

        #endregion

        #region 属性

        public DateTime? SelectedDateTime
        {
            get => (DateTime?)GetValue(SelectedDateTimeProperty);
            set => SetValue(SelectedDateTimeProperty, value);
        }

        public string Watermark
        {
            get => (string)GetValue(WatermarkProperty);
            set => SetValue(WatermarkProperty, value);
        }

        public bool IsReadOnly
        {
            get => (bool)GetValue(IsReadOnlyProperty);
            set => SetValue(IsReadOnlyProperty, value);
        }

        public bool Is24HourFormat
        {
            get => (bool)GetValue(Is24HourFormatProperty);
            set { 
                SetValue(Is24HourFormatProperty, value);

                OnPropertyChanged(nameof(Is24HourFormat));
            }
        }

        public DateTime MinDate
        {
            get => (DateTime)GetValue(MinDateProperty);
            set => SetValue(MinDateProperty, value);
        }

        public DateTime MaxDate
        {
            get => (DateTime)GetValue(MaxDateProperty);
            set => SetValue(MaxDateProperty, value);
        }

        public DateTime? SelectedDate
        {
            get => (DateTime?)GetValue(SelectedDateProperty);
            set => SetValue(SelectedDateProperty, value);
        }

        public DateTime DisplayDate
        {
            get => (DateTime)GetValue(DisplayDateProperty);
            set => SetValue(DisplayDateProperty, value);
        }

        public Brush BorderBrush
        {
            get => (Brush)GetValue(BorderBrushProperty);
            set => SetValue(BorderBrushProperty, value);
        }

        public string DateFormat
        {
            get => (string)GetValue(DateFormatProperty);
            set => SetValue(DateFormatProperty, value);
        }

        #endregion

        #region 绑定属性

        private string _displayText;
        public string DisplayText
        {
            get => _displayText;
            set
            {
                _displayText = value;
                OnPropertyChanged(nameof(DisplayText));
            }
        }

        private ObservableCollection<TimeItem> _hours = new ObservableCollection<TimeItem>();
        public ObservableCollection<TimeItem> Hours
        {
            get => _hours;
            set
            {
                _hours = value;
                OnPropertyChanged(nameof(Hours));
            }
        }

        private ObservableCollection<TimeItem> _minutes = new ObservableCollection<TimeItem>();
        public ObservableCollection<TimeItem> Minutes
        {
            get => _minutes;
            set
            {
                _minutes = value;
                OnPropertyChanged(nameof(Minutes));
            }
        }

        private ObservableCollection<AmPmItem> _amPmOptions = new ObservableCollection<AmPmItem>();
        public ObservableCollection<AmPmItem> AmPmOptions
        {
            get => _amPmOptions;
            set
            {
                _amPmOptions = value;
                OnPropertyChanged(nameof(AmPmOptions));
            }
        }

        private TimeItem _selectedHour;
        public TimeItem SelectedHour
        {
            get => _selectedHour;
            set
            {
                _selectedHour = value;
                OnPropertyChanged(nameof(SelectedHour));
                UpdateDateTimeFromTime();
            }
        }

        private TimeItem _selectedMinute;
        public TimeItem SelectedMinute
        {
            get => _selectedMinute;
            set
            {
                _selectedMinute = value;
                OnPropertyChanged(nameof(SelectedMinute));
                UpdateDateTimeFromTime();
            }
        }

        private AmPmItem _selectedAmPm;
        public AmPmItem SelectedAmPm
        {
            get => _selectedAmPm;
            set
            {
                _selectedAmPm = value;
                OnPropertyChanged(nameof(SelectedAmPm));
                if (SelectedAmPm.Value == 0)
                {
                    Is24HourFormat = true;
                }
                else
                {
                    Is24HourFormat = false;
                }
                UpdateDateTimeFromTime();
                InitializeTimeOptions();
            }
        }

        #endregion

        #region 构造函数

        public DateTimePicker()
        {
            InitializeComponent();
            DataContext = this;

            // 初始化时间选项
            InitializeTimeOptions();

            // 初始化AM/PM选项
            AmPmOptions.Add(new AmPmItem { Display = "AM", Value = 0 });
            AmPmOptions.Add(new AmPmItem { Display = "PM", Value = 12 });

            // 设置默认值
            SelectedAmPm = AmPmOptions.First();

            // 更新显示文本
            UpdateDisplayText();
        }

        private void InitializeTimeOptions()
        {
            Hours.Clear();
            Minutes.Clear();

            if (Is24HourFormat)
            {
                // 24小时制
                for (int i = 0; i < 24; i++)
                {
                    Hours.Add(new TimeItem { Display = i.ToString("00"), Value = i });
                }
            }
            else
            {
                // 12小时制
                for (int i = 1; i <= 12; i++)
                {
                    Hours.Add(new TimeItem { Display = i.ToString("00"), Value = i });
                }
            }

            for (int i = 0; i < 60;)
            {
                i += 15;
                Minutes.Add(new TimeItem { Display = i.ToString("00"), Value = i });

            }

            // 设置默认值
            SelectedHour = Hours.FirstOrDefault(h => h.Value == 0) ?? Hours.First();
            SelectedMinute = Minutes.FirstOrDefault(m => m.Value == 0) ?? Minutes.First();
        }

        #endregion

        #region 事件处理

        private static void OnSelectedDateTimeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (DateTimePicker)d;
            control.UpdateDisplayText();
            control.UpdateTimeFromDateTime();
        }

        private static void OnSelectedDateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (DateTimePicker)d;
            control.UpdateDateTimeFromDate();
        }

        private static void OnTimeFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (DateTimePicker)d;
            control.InitializeTimeOptions();
            control.UpdateTimeFromDateTime();
        }

        private static void OnDateFormatChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (DateTimePicker)d;
            control.UpdateDisplayText();
        }

        private void DropDownButton_Click(object sender, RoutedEventArgs e)
        {

            // 如果当前没有选择日期，则使用今天
            if (!SelectedDate.HasValue)
            {
                SelectedDate = DateTime.Today;
            }

            // 更新时间选择
            UpdateTimeFromDateTime();

            // 打开弹出窗口
            PART_Popup.IsOpen = true;
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            BorderBrush = Brushes.DodgerBlue;
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            BorderBrush = (Brush)Application.Current.TryFindResource("BorderBrush") ?? Brushes.LightGray;

            // 尝试解析输入的文本
            TryParseInputText();
        }

        private void TextBox_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TryParseInputText();
                e.Handled = true;
            }
            else if (e.Key == Key.Down && Keyboard.Modifiers == ModifierKeys.None)
            {
                DropDownButton_Click(sender, e);
                e.Handled = true;
            }
        }

        private void OKButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDate.HasValue)
            {
                UpdateDateTimeFromTime();
                PART_Popup.IsOpen = false;
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            PART_Popup.IsOpen = false;
        }

        private void NowButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedDateTime = DateTime.Now;
            UpdateTimeFromDateTime();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedDateTime = null;
            SelectedDate = null;
            PART_Popup.IsOpen = false;
        }

        #endregion

        #region 私有方法

        private void UpdateDisplayText()
        {
            if (SelectedDateTime.HasValue)
            {
                try
                {
                    DisplayText = SelectedDateTime.Value.ToString(DateFormat);
                }
                catch
                {
                    DisplayText = SelectedDateTime.Value.ToString("yyyy-MM-dd HH:mm");
                }
            }
            else
            {
                DisplayText = string.Empty;
            }
        }

        private void UpdateDateTimeFromDate()
        {
            if (!SelectedDate.HasValue) return;

            var date = SelectedDate.Value.Date;
            var time = SelectedDateTime?.TimeOfDay ?? TimeSpan.Zero;

            var newDateTime = date + time;

            // 检查边界
            if (newDateTime < MinDate) newDateTime = MinDate;
            if (newDateTime > MaxDate) newDateTime = MaxDate;

            SelectedDateTime = newDateTime;
        }

        private void UpdateDateTimeFromTime()
        {
            if (!SelectedDate.HasValue || SelectedHour == null || SelectedMinute == null) return;

            int hour = SelectedHour.Value;

            // 如果是12小时制，需要根据AM/PM调整
            if (!Is24HourFormat && SelectedAmPm != null)
            {
                hour = (SelectedHour.Value % 12) + SelectedAmPm.Value;
            }

            var date = SelectedDate.Value.Date;
            var time = new TimeSpan(hour, SelectedMinute.Value, 0);

            var newDateTime = date + time;

            // 检查边界
            if (newDateTime < MinDate) newDateTime = MinDate;
            if (newDateTime > MaxDate) newDateTime = MaxDate;
            
            SelectedDateTime = newDateTime;
        }

        private void UpdateTimeFromDateTime()
        {
            if (!SelectedDateTime.HasValue) return;

            var dt = SelectedDateTime.Value;

            // 更新日期
            SelectedDate = dt.Date;

            // 更新时间
            int hour = dt.Hour;
            int minute = dt.Minute;

            if (Is24HourFormat)
            {
                SelectedHour = Hours.FirstOrDefault(h => h.Value == hour) ?? Hours.First();
            }
            else
            {
                // 12小时制
                int displayHour = hour % 12;
                if (displayHour == 0) displayHour = 12;

                SelectedHour = Hours.FirstOrDefault(h => h.Value == displayHour) ?? Hours.First();
                SelectedAmPm = hour >= 12 ? AmPmOptions.Last() : AmPmOptions.First();
            }

            SelectedMinute = Minutes.FirstOrDefault(m => m.Value == minute) ?? Minutes.First();
        }

        private bool TryParseInputText()
        {
            if (string.IsNullOrWhiteSpace(DisplayText))
            {
                SelectedDateTime = null;
                return true;
            }

            if (DateTime.TryParse(DisplayText, CultureInfo.CurrentCulture, DateTimeStyles.None, out var result))
            {
                // 检查边界
                if (result < MinDate) result = MinDate;
                if (result > MaxDate) result = MaxDate;

                SelectedDateTime = result;
                UpdateTimeFromDateTime();
                return true;
            }

            // 尝试使用自定义格式解析
            try
            {
                if (DateTime.TryParseExact(DisplayText, DateFormat, CultureInfo.CurrentCulture,
                    DateTimeStyles.None, out result))
                {
                    if (result < MinDate) result = MinDate;
                    if (result > MaxDate) result = MaxDate;

                    SelectedDateTime = result;
                    UpdateTimeFromDateTime();
                    return true;
                }
            }
            catch
            {
                // 忽略格式错误
            }

            // 解析失败，恢复原值
            UpdateDisplayText();

            // 显示错误提示
            BorderBrush = Brushes.Red;
            var timer = new System.Windows.Threading.DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            timer.Tick += (s, e) =>
            {
                BorderBrush = (Brush)Application.Current.TryFindResource("BorderBrush") ?? Brushes.LightGray;
                timer.Stop();
            };
            timer.Start();

            return false;
        }

        #endregion


        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
    #region 辅助类

    public class TimeItem
    {
        public string Display { get; set; }
        public int Value { get; set; }
    }

    public class AmPmItem
    {
        public string Display { get; set; }
        public int Value { get; set; } // AM:0, PM:12
    }

    #endregion
}