using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 车场订单退款状态 add by wulefu 2018-04-19
    /// 从原车场订单状态拆出
    /// </summary>
    public enum ParkRefundStatus
    {
        /// <summary>
        /// 无需退款
        /// </summary>
        [Description("无需退款")]
        None = 0,

        /// <summary>
        /// 等退款
        /// </summary>
        [Description("待退款")]
        MoneyRefunding = 1,

        /// <summary>
        /// 退款成功
        /// </summary>
        [Description("退款成功")]
        RefundSuccess = 2,

        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFail = 3,

        /// <summary>
        /// 空
        /// </summary>
        [Description("")]
        Empty = 4,
        /// <summary>
        /// 已申请退款
        /// </summary>
        [Description("已申请退款")]
        RefundApplied = 5,
    }
}
