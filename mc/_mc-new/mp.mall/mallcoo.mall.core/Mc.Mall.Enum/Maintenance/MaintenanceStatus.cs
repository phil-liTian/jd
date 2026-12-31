using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 维保状态
    /// </summary>
    public enum MaintenanceStatus:int
    {
        /// <summary>
        /// 空缺
        /// </summary>
        [Description("空缺")]
        None =1,

        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal =2,

        /// <summary>
        /// 即将到期
        /// </summary>
        [Description("即将到期")]
        DueSoon =4,

        /// <summary>
        /// 已延期
        /// </summary>
        [Description("已延期")]
        Delayed =8,

        /// <summary>
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expired = 16,

        /// <summary>
        /// 已停用
        /// </summary>
        [Description("已停用")]
        Deactivated = 32,

        /// <summary>
        /// 待审核
        /// </summary>
        [Description("待审核")]
        WaitAudit = 64
    }
}
