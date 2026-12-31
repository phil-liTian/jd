using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum DiscountCouponReceiveLimitType:int
    {
        /// <summary>
        /// 人均领取上限
        /// </summary>
        PerGetLimit=1,
        /// <summary>
        /// 人均每日领取上限
        /// </summary>
        DailyPerGetLimit=2
    }
}
