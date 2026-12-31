using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 用户注销类型
    /// </summary>
    public enum UserLoginOffType
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 注销（会员注销）
        /// </summary>
        [Description("注销")]
        LoginOff=1,
        /// <summary>
        /// 注销并清除用户数据（用户注销）
        /// </summary>
        [Description("注销并清除用户数据")]
        LoginOffAndClearUserData=2
    }
}
