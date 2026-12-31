using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 权益使用渠道枚举
    /// </summary>
    public enum PrivilegeGrantChannel
    {
        /// <summary>
        /// 线下POS | 1
        /// </summary>
        [Description("线下POS")]
        OffLine_Pos = 1,

        /// <summary>
        /// 自动化营销 | 2
        /// </summary>
        [Description("自动化营销")]
        Marketing_Automation = 2,

        /// <summary>
        /// 付费会员卡 | 3
        /// </summary>
        [Description("付费会员卡")]
        MemberProCard = 3,

        /// <summary>
        /// CRM | 4
        /// </summary>
        [Description("CRM")]
        CRM = 4,
    }
}
