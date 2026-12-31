using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 订单支付状态
    /// </summary>
    public enum OrderPayStatus
    {
        /// <summary>
        /// 未知状态
        /// </summary>
        [Description("--")]
        UnKnow = 0,

        /// <summary>
        /// 未支付
        /// </summary>
        [Description("未支付")]
        UnPay = 1,

        /// <summary>
        /// 已支付
        /// </summary>
        [Description("已支付")]
        Payed=2,

        /// <summary>
        /// 已退款
        /// </summary>
        [Description("已退款")]
        Refund=3,

        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 4,

        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFail = -3,

        /// <summary>
        /// 支付超时
        /// </summary>
        [Description("支付超时")]
        Timeout = -2,

        /// <summary>
        /// 部分已退款
        /// </summary>
        [Description("部分已退款")]
        PartRefund = 5,

    }
}
