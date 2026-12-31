using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品价格比例调整类型
    /// </summary>
    public enum ScaleType
    {
        /// <summary>
        /// 批量调整积分
        /// </summary>
        Point=1,
        
        /// <summary>
        /// 批量调整销售价
        /// </summary>
        SumPrice=2,

    }
}
