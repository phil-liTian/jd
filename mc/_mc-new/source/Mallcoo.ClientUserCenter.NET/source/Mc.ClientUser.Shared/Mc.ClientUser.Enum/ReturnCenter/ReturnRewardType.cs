using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 奖励类型(暂时退货中心使用)
    /// </summary>
    public enum ReturnRewardType
    {
        /// <summary>
        /// 券
        /// </summary>
        [Description("券")]
        Coupon=1,
        /// <summary>
        /// 积分
        /// </summary>
        [Description("积分")]
        Bonus =2,
    }
}
