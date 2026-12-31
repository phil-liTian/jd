using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 活动报名审核状态枚举
    /// </summary>
    public enum AuditStatus
    {
        /// <summary>
        /// 未审核 | 1
        /// </summary>
        NotAudit = 1,

        /// <summary>
        /// 审核通过 | 2
        /// </summary>
        AuditYes = 2,

        /// <summary>
        /// 审核不通过 | 3
        /// </summary>
        AuditNo = 3,

        /// <summary>
        /// 无需审核 | 4
        /// </summary>
        NoNeedAudit = 4,

        /// <summary>
        /// 已取消 | 5
        /// </summary>
        Cancelled = 5
    }
}
