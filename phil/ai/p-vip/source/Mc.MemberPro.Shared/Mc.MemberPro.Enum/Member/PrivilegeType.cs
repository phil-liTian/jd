using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 权益类型枚举
    /// </summary>
    public enum PrivilegeType
    {
        /// <summary>
        /// 只展示 | 1
        /// </summary>
        [Description("只展示")]
        ShowOnly = 1,

        /// <summary>
        /// 第三方权益 | 2
        /// </summary>
        [Description("第三方权益")]
        Third_Party = 2,

        /// <summary>
        /// 智能营销(自动发放类权益) | 3
        /// </summary>
        [Description("智能营销(自动发放类权益)")]
        Marketing_Automation = 3,

        /// <summary>
        /// 主动领取 | 4
        /// </summary>
        [Description("主动领取")]
        Initiative_Get = 4,

        /// <summary>
        /// 参与资格类权益 | 5
        /// </summary>
        [Description("参与资格类权益")]
        JoinRight =5,
    }
}
