using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 退款单状态
    /// </summary>
    public enum RefundOrderStatus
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
        [Description("退款审核驳回")]
        AuditReject = 30,
        /// <summary>
        /// 退款审核成功
        /// </summary>
        [Description("退款审核成功")]
        AuditSuccess = 40,
        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        WaitRefund = 50,
        /// <summary>
        /// 已退款（退款成功）
        /// </summary>
        [Description("已退款")]
        Refunded = 60,
        /// <summary>
        /// 退款失败
        /// </summary>
        [Description("退款失败")]
        RefundFailed = 70,
    }
}
