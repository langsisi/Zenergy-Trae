using Dm.filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zenergy.Entity.DomainModels;

namespace Zenergy.Core.UserManage
{
    public class UserContext
    {
        /// <summary>
        /// 登录成功后触发主界面导航栏更新
        /// </summary>
        public static event Action<string> LogInEvent;
        
        /// <summary>
        /// 注销成功后触发
        /// </summary>
        public static event Action LogOutEvent;
        
        public UserContext() 
        {
        }
        
        /// <summary>
        /// 登录用户信息
        /// </summary>
        public static UserInfo UserInfo { get; private set; }
        
        public void LogInfo(Func<UserInfo> sub)
        {
            UserInfo = sub();
            LogInEvent?.Invoke(UserInfo.UserName);
        }
        
        /// <summary>
        /// 注销登录
        /// </summary>
        public void LogOut()
        {
            UserInfo = null;
            LogOutEvent?.Invoke();
        }
    }
}
