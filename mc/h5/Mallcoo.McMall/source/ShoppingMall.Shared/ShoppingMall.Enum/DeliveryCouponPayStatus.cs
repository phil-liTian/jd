using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 提货卷付款状态
    /// </summary>
    public enum DeliveryCouponPayStatus
    {
        /// <summary>
        /// 已支付（支付成功）
        /// </summary>
        [Description("已支付")]
        PaySuccess = 0,

        /// <summary>
        /// 退款中|1
        /// </summary>
        [Description("退款中")]
        Refunding = 1,

        /// <summary>
        /// 已退款（退款成功）|2
        /// </summary>
        [Description("已退款")]
        RefundSuccess = 2,

        /// <summary>
        /// 退款失败|3
        /// </summary>
        [Description("退款失败")]
        RefundFailed = 3
    }
}
