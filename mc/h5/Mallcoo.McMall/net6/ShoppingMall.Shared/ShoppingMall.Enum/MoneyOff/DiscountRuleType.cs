using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    ///     满减/满折优惠规则类别
    /// </summary>
    [Description("优惠规则类别")]
    public enum DiscountRuleType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 阶梯满减 | 1
        /// </summary>
        [Description("阶梯满减")]
        DiscountAmount = 1,

        /// <summary>
        /// 循环满减 | 2
        /// </summary>
        [Description("循环满减")]
        DiscountRate = 2
    }
}
