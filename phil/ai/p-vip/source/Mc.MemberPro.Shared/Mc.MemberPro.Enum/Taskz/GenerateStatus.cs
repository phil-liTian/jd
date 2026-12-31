using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 兑换码自动生成任务状态枚举
    /// </summary>
    public enum GenerateStatus
    {
        /// <summary>
        /// 未激活 | 1
        /// </summary>
        [Description("未激活")]
        NotActive = 1,

        /// <summary>
        /// 激活 | 2
        /// </summary>
        [Description("激活")]
        Active = 2,

        /// <summary>
        /// 完成 | 3
        /// </summary>
        [Description("完成")]
        Completed = 3,
    }
}
