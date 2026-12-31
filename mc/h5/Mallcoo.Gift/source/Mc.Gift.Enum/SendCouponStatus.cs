using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 发券状态
    /// </summary>
    public enum SendCouponStatus
    {
        /// <summary>
        /// 未发券
        /// </summary>
        [Description("未发券")]
        UnSendCoupon = 0,

        /// <summary>
        /// 已发券
        /// </summary>
        [Description("已发券")]
        SentCoupon = 1,

        /// <summary>
        /// 发券超时
        /// </summary>
        [Description("发券超时")]
        SendCouponTimeout = 2,

        /// <summary>
        /// 已退库存
        /// </summary>
        [Description("已退库存")]
        ReturnedCoupon = 3,

        /// <summary>
        /// 部分已发券
        /// </summary>
        [Description("部分已发券")]
        PartCoupon = 4,
    }
}
