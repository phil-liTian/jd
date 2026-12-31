using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 猫酷众包-审核动作操作日志类型
    /// </summary>
    public enum RVApprovedActionLogType
    {
        /// <summary>
        /// 商场审核介入
        /// </summary>
        [Description("介入审核")]
        MallApprovedIntervene=1,
        /// <summary>
        /// 众包指派审核
        /// </summary>
        [Description("指派商场")]
        AssignMallApproved = 2,
        /// <summary>
        /// 重置猫酷
        /// </summary>
        [Description("重置猫酷")]
        ReceiptVerifyReset=3
    }
}
