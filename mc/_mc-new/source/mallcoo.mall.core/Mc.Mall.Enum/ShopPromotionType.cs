using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 商户、商场的优惠活动团购类型
    /// </summary>
    public enum ShopPromotionType
    {
        /// <summary>
        /// 代金券
        /// </summary>
        Cash = 1,

        /// <summary>
        /// 折扣券
        /// </summary>
        Discount = 2,

        /// <summary>
        /// 兑换
        /// </summary>
        Exchange = 3,

        /// <summary>
        /// 优惠券
        /// </summary>
        Promotion = 4,

        /// <summary>
        /// 停车券
        /// </summary>
        Park = 5,

        /// <summary>
        /// 团购
        /// </summary>
        Group = 6,
    }
}
