using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 兑换码生成状态枚举
    /// </summary>
    public enum CreateDetailStatus
    {
        /// <summary>
        /// 未生成 | 1
        /// </summary>
        [Description("未生成")]
        NotStart = 1,

        /// <summary>
        /// 生成中 | 2
        /// </summary>
        [Description("生成中")]
        OnProgress = 2,

        /// <summary>
        /// 已生成 | 3
        /// </summary>
        [Description("已生成")]
        Completed = 3,

        /// <summary>
        /// 已过期 | 4
        /// </summary>
        [Description("已过期")]
        Expired = 4,
    }
}
