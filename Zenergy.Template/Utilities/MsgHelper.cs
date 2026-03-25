using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Zenergy.Template.Utilities
{
    /// <summary>
    /// 提示弹窗一致性
    /// </summary>
    public  static class MsgHelper
    {
        public static MessageBoxResult ShowError(string errorMsg)
        {
            return MessageBox.Show(errorMsg, @"错误", MessageBoxButton.OKCancel, MessageBoxImage.Error);
        }
        public static MessageBoxResult ShowError(this Window window, string errorMsg)
        {
            return MessageBox.Show(window,errorMsg, @"错误", MessageBoxButton.OKCancel, MessageBoxImage.Error);
        }

        public static MessageBoxResult ShowInformation(string InformationMsg)
        {
            return MessageBox.Show(InformationMsg, "信息",MessageBoxButton.OKCancel, MessageBoxImage.Information);
        }

        public static MessageBoxResult ShowWarning(string WarningMsg)
        {
            return MessageBox.Show(WarningMsg, @"警告", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
        }
    }
}
