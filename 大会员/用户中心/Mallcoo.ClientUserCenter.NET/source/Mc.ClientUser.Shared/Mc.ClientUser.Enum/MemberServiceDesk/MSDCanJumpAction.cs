using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 客服台可跳转业务操作
    /// </summary>
    public enum MSDCanJumpAction
    {
        /// <summary>
        /// 录入消费积分
        /// </summary>
        [Description("录入消费积分")]
        Consume = 1,
        /// <summary>
        /// 券核销
        /// </summary>
        [Description("券核销")]
         CouponVerify = 2,
        /// <summary>
        /// 兑换礼品
        /// </summary>
        [Description("兑换礼品")]
        GiftExchange = 3,
        /// <summary>
        /// 活动报名
        /// </summary>
        [Description("活动报名")]
        ActivityEntry = 4,
    }
}
