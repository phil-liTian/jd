using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 营销资源类型枚举
    /// </summary>
    public enum PrivilegeResourceType
    {
        /// <summary>
        /// 卡券 | 1
        /// </summary>
        [Description("卡券")]
        Coupon = 1,

        /// <summary>
        /// 短信 | 2
        /// </summary>
        [Description("短信")]
        SMS = 2,

        /// <summary>
        /// 微信 | 3
        /// </summary>
        [Description("微信")]
        Wechat = 3,

        /// <summary>
        /// 积分 | 4
        /// </summary>
        [Description("积分")]
        integral = 4,

        /// <summary>
        /// 多倍积分 | 5
        /// </summary>
        [Description("多倍积分")]
        PointsTimes = 5,

        /// <summary>
        /// 满赠机会 | 6
        /// </summary>
        [Description("满赠机会")]
        BonusChance = 6,

        /// <summary>
        /// 抽奖机会 | 7
        /// </summary>
        [Description("抽奖机会")]
        LotteryChance = 7,
    }
}
