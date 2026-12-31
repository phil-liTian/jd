using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 用户操作
    /// </summary>
    public enum UserOperate
    {
        /// <summary>
        /// 注册
        /// </summary>
        Register=1,

        /// <summary>
        /// 开卡
        /// </summary>
        OpenCard=2,

        /// <summary>
        /// 绑卡
        /// </summary>
        BindCard=3,
        /// <summary>
        /// 修改账号和会员手机号
        /// </summary>
        UpdateAccountAndVipMobile = 4,

    }
}
