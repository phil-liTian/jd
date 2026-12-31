using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 会员权益 规则类型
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

        /// <summary>
        /// 会员等级优惠--阶梯满减
        /// </summary>
        StepMoneyOff=4,

        /// <summary>
        /// 会员等级优惠--循环满减
        /// </summary>
        CycleMoneyOff = 5,

    }
}
