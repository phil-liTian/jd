using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 车场订单退权益状态 add by wulefu 2018-04-19
    /// 从原车场订单状态拆出
    /// </summary>
    public enum ParkDiscountStatus
    {
        /// <summary>
        /// 无需退权益
        /// </summary>
        None = 0,

        /// <summary>
        /// 等退权益
        /// </summary>
        MoneyRefunding = 1,

        /// <summary>
        /// 已退权益
        /// </summary>
        RefundSuccess = 2,

        /// <summary>
        /// 退权益失败
        /// </summary>
        RefundFail = 3,

        /// <summary>
        /// 空
        /// </summary>
        Empty = 4,
    }
}
