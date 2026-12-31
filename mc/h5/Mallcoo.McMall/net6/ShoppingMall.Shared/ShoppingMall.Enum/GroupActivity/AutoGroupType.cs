using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 自动拼团类型
    /// </summary>
   public enum AutoGroupType
    {
        /// <summary>
        ///所有未拼成的团
        /// </summary>
        AllGroup = 1,
        /// <summary>
        /// 参团人数大于等于N的团
        /// </summary>
        NumberlimitGroup = 2,
    }
}
