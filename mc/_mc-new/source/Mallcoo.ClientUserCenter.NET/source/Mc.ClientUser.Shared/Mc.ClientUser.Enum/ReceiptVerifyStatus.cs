using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 小票审核状态
    /// </summary>
    public enum ReceiptVerifyStatus
    {
        /// <summary>
        /// 通过审核
        /// </summary>
        [Description("通过审核")]
        Approved = 1,
        /// <summary>
        /// 审核中
        /// </summary>
        [Description("审核中")]
        Approving = 2,
        /// <summary>
        /// 驳回
        /// </summary>
        [Description("驳回")]
        Reject = -1,
        /// <summary>
        /// 取消审核
        /// </summary>
        [Description("取消审核")]
        Cancel = -2,
        /// <summary>
        /// 跳过审核
        /// </summary>
        [Description("跳过审核")]
        JumpOver = 3,
        /// <summary>
        /// 指派商场审核
        /// </summary>
        [Description("指派商场审核")]
        AssignMallApprove=4
    }
}
