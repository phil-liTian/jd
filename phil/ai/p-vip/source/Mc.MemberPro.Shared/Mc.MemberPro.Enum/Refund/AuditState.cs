using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 退款审核状态
    /// </summary>
    [Description("审核状态")]
    public enum AuditState
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 待审核 | 1
        /// </summary>
        [Description("待审核")]
        Waiting = 1,

        /// <summary>
        /// 审核通过 | 2
        /// </summary>
        [Description("审核通过")]
        Pass = 2,

        /// <summary>
        /// 审核驳回 | 3
        /// </summary>
        [Description("审核驳回")]
        Reject = 3
    }
}
