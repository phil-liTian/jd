using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.ITC
{
    /// <summary>
    /// 审核枚举
    /// </summary>
    public enum AuditStatus
    {
        /// <summary>
        /// 未审核 | 1
        /// </summary>
        [Description("待审核")]
        NotAudit = 1,

        /// <summary>
        /// 审核通过 | 2
        /// </summary>
        [Description("审核通过")]
        AuditYes = 2,

        /// <summary>
        /// 审核不通过 | 3
        /// </summary>
        [Description("审核不通过")]
        AuditNo = 3
    }
}
