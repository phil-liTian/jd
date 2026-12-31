using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 付费会员状态枚举
    /// </summary>
    public enum MemberPlusStatus
    {
        /// <summary>
        /// 生效中 | 1
        /// </summary>
        [Description("生效中")]
        Take_Effect = 1,

        /// <summary>
        /// 已过期 | 2
        /// </summary>
        [Description("已过期")]
        Expire = 2,

        /// <summary>
        /// 未生效 | 3
        /// </summary>
        [Description("未生效")]
        Un_Effect = 3,

        /// <summary>
        /// 已失效 | 4
        /// </summary>
        [Description("已失效")]
        Lost_Effect = 4,
    }
}
