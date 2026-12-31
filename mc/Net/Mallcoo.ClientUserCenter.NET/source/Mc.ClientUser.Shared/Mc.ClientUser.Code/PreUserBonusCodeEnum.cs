using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// 积分引导开卡异常code（2300-2350）
    /// </summary>
    public enum PreUserBonusCodeEnum
    {
        /// <summary>
        /// 未开通自动积分
        /// </summary>
        [Description("未开通自动积分")]
        UnSupported = 2300,

        /// <summary>
        /// 超过可发放时间
        /// </summary>
        [Description("超过可发放时间")]
        OverTime=2301,
    }
}
