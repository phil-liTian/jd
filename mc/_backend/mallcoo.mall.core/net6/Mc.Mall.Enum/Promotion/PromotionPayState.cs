using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 活动支付状态
    /// </summary>
    public enum PromotionPayState
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None=0,

        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        Watting =10,

        /// <summary>
        /// 已支付
        /// </summary>
        [Description("已支付")]
        PaySuccess = 20,

        /// <summary>
        /// 支付失败
        /// </summary>
        [Description("支付失败")]
        PayFaile = 30,

        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 40,

        /// <summary>
        /// 退款成功【已退款】
        /// </summary>
        [Description("已退款")]
        RefundSuccess = 50,

        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFaile = 60,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        IsCancel = 70,
    }
}
