using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Enum
{
    /// <summary>
    /// 审核状态
    /// </summary>
    public enum ApproveStatus
    {
        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        Approving = 0,

        /// <summary>
        /// 已审核
        /// </summary>
        [Description("已审核")]
        Approved = 1,

        /// <summary>
        /// 已驳回
        /// </summary>
        [Description("已驳回")]
        Reject = 2,
    }
}
