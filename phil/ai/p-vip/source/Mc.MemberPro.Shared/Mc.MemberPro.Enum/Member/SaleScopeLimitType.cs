using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum.Member
{
    /// <summary>
    /// 付费会员价格管理 - 价格规格 - 限制
    /// </summary>
    public enum SaleScopeLimitType : int
    {
        /// <summary>
        /// 无 | 0
        /// </summary>
        [Description("无")]
        None = 0,

        /// <summary>
        /// 初次开通可用 | 1
        /// </summary>
        [Description("初次开通可用")]
        FirstJoin = 1,

        /// <summary>
        /// 续费可用 | 2
        /// </summary>
        [Description("续费可用")]
        Change = 2,

        /// <summary>
        /// CardChange| 3
        /// </summary>
        [Description("切换卡级")]
        CardChange=3,

        /// <summary>
        /// 激活 | 4
        /// </summary>
        [Description("激活")]
        Activate = 4,
    }
}
