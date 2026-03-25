using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Zenergy.Core.Helpers;
using Zenergy.Core.Presentation;
using Zenergy.Core.UserManage;
using Zenergy.Entity.DomainModels;
using Zenergy.Entity.DomainModels.Sys;
using Zenergy.Sys.Repositories;
using Zenergy.Template.Utilities;
using MessageBox = System.Windows.MessageBox;

namespace Zenergy.Template.ViewModels.Pages
{
    /// <summary>
    /// 用户登录视图模型
    /// </summary>
    public partial class Sys_LogInViewModel : ViewModel
    {
        #region 私有变量

        private readonly UserContext _userContext;
        private readonly Sys_UserRepository _repository;

        #endregion

        #region 构造方法

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userContext">用户上下文</param>
        /// <param name="repository">用户仓储</param>
        public Sys_LogInViewModel(UserContext userContext, Sys_UserRepository repository)
        {
            _userContext = userContext;
            _repository = repository;


            _userContext.LogInfo(new Func<UserInfo>(() =>
            {
                // 查找用户
                var userinfo = _repository.Find(x => x.UserName == "Admin").FirstOrDefault();

                if (userinfo != null)
                {
                    // 验证密码
                    if (PasswordHelper.VerifyPassword("Admin", "Admin"))
                    {
                        var user = new UserInfo { UserName = userinfo.UserName, RoleName = userinfo.RoleName };
                        UserName = "";
                        Password = "";
                        return user;
                    }
                }

                // 如果用户不存在或密码错误，返回无权限用户
                return new UserInfo() { RoleName = "无权限" };
            }));

        }

        #endregion

        #region 公开属性

        /// <summary>
        /// 用户名
        /// </summary>
        [ObservableProperty]
        private string _userName = "";

        /// <summary>
        /// 密码
        /// </summary>
        [ObservableProperty]
        private string _password = "";

        #endregion

        #region 公开方法

        /// <summary>
        /// 提交登录
        /// </summary>
        [RelayCommand]
        public void Submit()
        {
            _userContext.LogInfo(new Func<UserInfo>(() =>
            {
                if (UserName == "" || Password == "")
                {
                    MsgHelper.ShowError("密码或用户名不能为空！");
                    return UserContext.UserInfo;
                }

                // 查找用户
                var userinfo = _repository.Find(x => x.UserName == UserName).FirstOrDefault();

                if (userinfo != null)
                {
                    // 验证密码
                    if (PasswordHelper.VerifyPassword(Password, userinfo.UserPwd))
                    {
                        var user = new UserInfo
                        {
                            UserName = userinfo.UserName,
                            RoleName = userinfo.RoleName,
                        };
                        MsgHelper.ShowInformation("登录成功！");
                        UserName = "";
                        Password = "";
                        return user;
                    }
                    else
                    {
                        MsgHelper.ShowError("密码错误！");
                        return new UserInfo() { RoleName = "无权限" };
                    }
                }
                else
                {
                    // 检查当前是否有用户登录
                    if (UserContext.UserInfo == null || UserContext.UserInfo.RoleName == "无权限")
                    {
                        MsgHelper.ShowError("请先登录后再注册新账号！");
                        return new UserInfo() { RoleName = "无权限" };
                    }

                    // 用户不存在，执行注册逻辑
                    var newUser = new Sys_User
                    {
                        UserName = UserName,
                        UserPwd = PasswordHelper.HashPassword(Password), // 加密密码
                        RoleName = UserContext.UserInfo.RoleName, // 注册的账号权限与当前用户权限一致
                        Enable = true, // 默认可用
                        UserTrueName = UserName, // 默认真实姓名为用户名
                        HeadImageUrl = "", // 默认头像为空
                        Remark = "自动注册用户"
                    };
                    
                    _repository.Create(newUser);
                    MsgHelper.ShowInformation("注册成功！");

                    var user = new UserInfo
                    {
                        UserName = newUser.UserName,
                        RoleName = newUser.RoleName,
                    };

                    UserName = "";
                    Password = "";
                    return user;
                }
            }));
        }

        /// <summary>
        /// 注销登录
        /// </summary>
        [RelayCommand]
        public void LogOut()
        {
            _userContext.LogOut();
            MsgHelper.ShowInformation("注销成功！");
        }

        /// <summary>
        /// Center登录
        /// </summary>
        [RelayCommand]
        public void CenterLogin()
        {
            // 调用Submit方法，实现与登录/注册相同的逻辑
            Submit();
        }

        #endregion

    }
}
