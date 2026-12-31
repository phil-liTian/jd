using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum DiscountCouponJoinLimitType:int
    {
        /// <summary>
        /// 单人使用上限
        /// </summary>
        PerUsedLimit=1,
        /// <summary>
        /// 单笔订单使用上限
        /// </summary>
        OrderUsedLimit=2
    }
}
