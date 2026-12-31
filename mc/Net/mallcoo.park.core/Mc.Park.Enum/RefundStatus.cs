using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 退款状态
    /// </summary>
    public enum RefundStatus
    {
        /// <summary>
        /// 等待自动退款
        /// </summary>
        WaitRefundAuto = 0,

        /// <summary>
        /// 等待手动退款
        /// </summary>
        WaitRefundManual = 1,

        /// <summary>
        /// 需要重试
        /// </summary>
        NeedRefundRetry = 2,

        /// <summary>
        /// 退款失败
        /// </summary>
        RefundFail = 3,

        /// <summary>
        /// 退款成功
        /// </summary>
        RefundSuccess = 4,

        /// <summary>
        /// 退款中
        /// </summary>
        MoneyRefunding = 5,

        /// <summary>
        /// 回滚抵扣中
        /// </summary>
        DeduRefunding = 6,
    }
}
