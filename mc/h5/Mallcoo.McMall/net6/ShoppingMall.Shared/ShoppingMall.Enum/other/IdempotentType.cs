using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.other
{
    /// <summary>
    /// 幂等类型
    /// </summary>
    public enum IdempotentType
    {
        /// <summary>
        /// 每日商品数据统计
        /// </summary>
        ProductStats=1,

        /// <summary>
        /// 商品30天销量统计
        /// </summary>
        ProductDays=2,

        /// <summary>
        /// 商户30天销量统计
        /// </summary>
        ShopProductDays=3,
    }
}
