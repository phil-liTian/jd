using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 会员类别
    /// </summary>
    public enum MembershipType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 商场基础会员 | 1
        /// </summary>
        MallCard = 1,

        /// <summary>
        /// 付费会员 | 2
        /// </summary>
        VipCard = 2,
    }
}
