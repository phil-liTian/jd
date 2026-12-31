using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 勋章 规则类型
    /// </summary>
    public enum MedalRuleType
    {
        /// <summary>
        /// 勋章专享
        /// </summary>
        OnlyForVip = 1,

        /// <summary>
        ///勋章优惠
        /// </summary>
        Promotion=2,

        /// <summary>
        /// 勋章专享 &&  勋章优惠
        /// </summary>
        VipPromotion = 3,
    }
}
