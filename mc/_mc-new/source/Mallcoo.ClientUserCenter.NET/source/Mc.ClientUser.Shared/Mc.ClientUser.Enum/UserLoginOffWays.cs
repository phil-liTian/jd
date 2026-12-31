using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 用户注销方式
    /// </summary>
    public enum UserLoginOffWays
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 用户主动
        /// </summary>
        [Description("用户C端主动")]
        UserInitiative=1,
        /// <summary>
        /// 接口调用
        /// </summary>
        [Description("接口调用")]
        InterfaceCall=2,
        /// <summary>
        /// 后台注销
        /// </summary>
        [Description("后台注销")]
        Mp = 3,
    }
}
