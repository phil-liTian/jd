using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 报名支付方式
    /// </summary>
    public enum PromotionPayType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("免费")]
        Free = 0,

        /// <summary>
        /// 全积分
        /// </summary>
        [Description("全积分")]
        AllBonus = 1,

        /// <summary>
        /// 全金额
        /// </summary>
        [Description("全金额")]
        AllMoney =2,


        /// <summary>
        /// 混合支付
        /// </summary>
        [Description("混合支付")]
        Mixed = 3,

    }
}
