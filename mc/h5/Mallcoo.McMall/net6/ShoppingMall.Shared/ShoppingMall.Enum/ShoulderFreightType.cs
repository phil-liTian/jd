using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 承担运费类型
    /// </summary>
    public enum ShoulderFreightType
    {
        /// <summary>
        /// 自定义运费|1
        /// </summary>
        CustomFreight = 1,

        /// <summary>
        /// 卖家承担运费|2
        /// </summary>
        SellersShoulderFreight = 2
    }
}
