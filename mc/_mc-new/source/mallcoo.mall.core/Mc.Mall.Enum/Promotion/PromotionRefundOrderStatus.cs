using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 退款单状态
    /// </summary>
    public enum PromotionRefundOrderStatus
    {
        /// <summary>
        /// 初始化
        /// </summary>
        [Description("初始化")]
        None = 0,

        /// <summary>
        /// 退还中
        /// </summary>
        [Description("退还中")]
        Refunding = 10,

        /// <summary>
        /// 退还成功
        /// </summary>
        [Description("退还成功")]
        RefundSuccess = 20,

        /// <summary>
        /// 退还失败
        /// </summary>
        [Description("退还失败")]
        RefundFaile = 30,

        /// <summary>
        /// 退款待审核
        /// </summary>
        [Description("退款待审核")]
        RefundAudit = 40,

        /// <summary>
        /// 取消退款
        /// </summary>
        [Description("取消退款")]
        CancelRefund = 50,

        /// <summary>
        /// 待退款
        /// </summary>
        [Description("待退款")]
        RefundAuditing = 60,

        /// <summary>
        /// 退款审核驳回
        /// </summary>
        [Description("退款审核驳回")]
        RefundAuditReject = 70,
    }
}
