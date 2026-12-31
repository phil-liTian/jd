using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 退款状态
    /// </summary>
    public enum PromotionRefundStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None=0,

        /// <summary>
        /// 未退款
        /// </summary>
        [Description("未退款")]
        NotRefund = 1,

        /// <summary>
        /// 退款审核中
        /// </summary>
        [Description("退款审核中")]
        RefundAudit =2,

        ///// <summary>
        ///// 排队中
        ///// </summary>
        //[Description("排队中")]
        //Queue = 4,

        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        Refunding = 8,

        /// <summary>
        /// 已退款
        /// </summary>
        [Description("已退款")]
        Refunded = 16,

    }
}
