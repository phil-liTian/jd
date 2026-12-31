using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券激活状态枚举
    /// </summary>
    public enum ActiveStatus
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 草稿 | 1
        /// </summary>
        [Description("草稿")]
        Draft = 1,

        /// <summary>
        /// 已激活 | 2
        /// </summary>
        [Description("已激活")]
        Activated = 2,

        /// <summary>
        /// 已停用 | 3
        /// </summary>
        [Description("已停用")]
        Disabled = 3,

        /// <summary>
        /// 已驳回 | 4
        /// </summary>
        [Description("已驳回")]
        Reject = 4
    }
}
