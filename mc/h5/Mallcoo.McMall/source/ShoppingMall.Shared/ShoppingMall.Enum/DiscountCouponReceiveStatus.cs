using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    public enum DiscountCouponReceiveStatus:int
    {
        /// <summary>
        /// 未投放
        /// </summary>
        UnAvailable = 1,
        /// <summary>
        /// 已投放
        /// </summary>
        Available = 2,
        deleted=99
    }
}
