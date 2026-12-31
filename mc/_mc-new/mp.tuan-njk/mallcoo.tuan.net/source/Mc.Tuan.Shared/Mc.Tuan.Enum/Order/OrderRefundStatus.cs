using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 退款状态
    /// </summary>
    public enum OrderRefundStatus
    {
        /// <summary>
        /// 空
        /// </summary>
        [Description("空")]
        None = 0,
        /// <summary>
        /// 审核中
        /// </summary>
        [Description("退款审核中")]
        Auditing = 10,
        /// <summary>
        /// 取消退款
        /// </summary>
        [Description("取消退款")]
        UserCancel = 20,
        /// <summary>
        /// 退款审核失败
        /// </summary>
        [Description("退款审核失败")]
        AuditFail = 30,
        /// <summary>
        /// 退款审核成功
        /// </summary>
        [Description("退款审核成功")]
        AuditSuccess = 40,
        /// <summary>
        /// 等待退款
        /// </summary>
        [Description("等待退款")]
        WaitRefund = 50,
        /// <summary>
        /// 退款成功
        /// </summary>
        [Description("退款成功")]
        Refunded = 60,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFailed = 70,
        /// <summary>
        /// 手动退款
        /// </summary>
        [Description("手动退款")]
        ManualRefund = 80,

        /// <summary>
        /// 退款申请中
        /// </summary>
        [Description("退款申请中")]
        RefundApplying = 90,

        
    }
}
