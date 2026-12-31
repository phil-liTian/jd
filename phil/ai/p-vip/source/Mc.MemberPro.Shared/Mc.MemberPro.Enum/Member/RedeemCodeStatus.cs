using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 兑换码兑换状态枚举
    /// </summary>
    public enum RedeemCodeStatus
    {
        /// <summary>
        /// 未兑换 | 1
        /// </summary>
        [Description("未兑换")]
        NotRedeem = 1,

        /// <summary>
        /// 已兑换 | 2
        /// </summary>
        [Description("已兑换")]
        Redeemed = 2,

        /// <summary>
        /// 已过期 | 3
        /// </summary>
        [Description("已过期")]
        Expired = 3,
    }
}
