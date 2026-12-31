using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 层级类别
    /// </summary>
    public enum TierType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 商场自己的 | 1
        /// </summary>
        Self = 1,

        /// <summary>
        /// 公共商品层的 | 2
        /// </summary>
        Public = 2,

        /// <summary>
        /// 集团公共层 | 3
        /// </summary>
        Group = 3,
    }
}
