using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 优惠类型
    /// </summary>
    public enum PromotionType
    {
        /// <summary>
        /// 折扣
        /// </summary>
        [Description("折扣")]
        Discount = 1,
        /// <summary>
        /// 满减
        /// </summary>
        [Description("满减")]
        FullReduction = 2,
        /// <summary>
        /// 随机立减
        /// </summary>
        [Description("随机立减")]
        RandomReduction = 3,
        /// <summary>
        /// 免运费
        /// </summary>
        [Description("免运费")]
        FreeShipping = 4,
        /// <summary>
        /// 积分抵扣
        /// </summary>
        [Description("积分抵扣")]
        PointDeduction = 5,
        /// <summary>
        /// 优惠券
        /// </summary>
        [Description("优惠券")]
        Coupon = 6,
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other = 500
    }
}
