using CommunityToolkit.Mvvm.ComponentModel;
using Wpf.Ui.Abstractions.Controls;

namespace Zenergy.Core.Presentation;

/// <summary>
/// WPF ViewModel 基类
/// 提供导航支持和 MVVM 基础功能
/// </summary>
/// <remarks>
/// 功能特性：
/// 1. 继承自 ObservableObject，支持属性变更通知
/// 2. 实现 INavigationAware 接口，支持页面导航
/// 3. 提供导航生命周期钩子方法
/// </remarks>
public abstract partial class ViewModel : ObservableObject, INavigationAware
{
    /// <summary>
    /// 异步导航到页面时调用
    /// </summary>
    /// <returns>异步任务</returns>
    public virtual Task OnNavigatedToAsync()
    {
        OnNavigatedTo();

        return Task.CompletedTask;
    }

    /// <summary>
    /// 导航到页面时调用
    /// </summary>
    // ReSharper disable once MemberCanBeProtected.Global
    public virtual void OnNavigatedTo() { }

    /// <summary>
    /// 异步从页面导航离开时调用
    /// </summary>
    /// <returns>异步任务</returns>
    public virtual Task OnNavigatedFromAsync()
    {
        OnNavigatedFrom();

        return Task.CompletedTask;
    }

    /// <summary>
    /// 从页面导航离开时调用
    /// </summary>
    public virtual void OnNavigatedFrom() { }
}
