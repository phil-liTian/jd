using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 满额包邮方式枚举
    /// </summary>
    public enum SatisfyPinkageType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 按销售价 | 1
        /// </summary>
        SalePrice = 1,

        /// <summary>
        /// 按优惠价
        /// </summary>
        DiscountPrice = 2,
    }
}
