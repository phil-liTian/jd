using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 支付订单状态枚举
    /// </summary>
    public enum PayOrderStatus
    {
        /// <summary>
        /// 撤销|-1
        /// </summary>
        Cencel = -1,

        /// <summary>
        /// 待支付|1
        /// </summary>
        WaitPay = 1,

        /// <summary>
        /// 已支付|2
        /// </summary>
        Payed = 2,

        /// <summary>
        /// 退款中|3
        /// </summary>
        Refunding = 3,

        /// <summary>
        /// 已退款（退款成功）|4
        /// </summary>
        RefundSuccess = 4,

        /// <summary>
        /// 部分退款（只为团购订单添加） | 5
        /// 这个状态是新加的，以前订单部分退款成功，状态为RefundSuccess； 
        /// 部分退款失败，状态为RefundFail；
        /// 现在部分退款成功和失败的状态都为PartialRefund
        /// </summary>
        PartialRefund = 5,

        /// <summary>
        /// 超时|-2
        /// </summary>
        Out = -2,

        /// <summary>
        /// 退款失败|-3
        /// </summary>
        RefundFail = -3,

        /// <summary>
        /// 微信已处理，但微信还未真正扣款 add by wulefu 2018-03-16
        /// </summary>
        WexinDealed = 7,
    }
}
