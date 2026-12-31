using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 业务池类型
    /// </summary>
   public enum BusinessType:int
    {
        /// <summary>
        /// 未配置
        /// </summary>
        [Description("未配置")]
        UnKnwon = 0,

        /// <summary>
        /// 会员池
        /// </summary>
        [Description("会员池")]
        MemberPool = 1,
        /// <summary>
        /// 积分池
        /// </summary>
        [Description("积分池")]
        BonusPool = 2,
        /// <summary>
        /// 会员积分池
        /// </summary>
        [Description("会员积分池")]
        MemberBonusPool = 3,
    }
}
