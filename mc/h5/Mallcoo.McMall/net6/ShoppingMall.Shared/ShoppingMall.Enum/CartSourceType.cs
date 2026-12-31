using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 购物车数据来源
    /// </summary>
    public enum CartSourceType
    {
        /// <summary>
        /// 常规电商
        /// </summary>
        Normal=0,

        /// <summary>
        /// 餐饮
        /// </summary>
        TakeOut=1,
    }
}
