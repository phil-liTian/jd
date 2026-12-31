using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 订单支付方式
    /// 注：多种支付方式用 “|”和“&”来表示
    /// </summary>
    public enum PaymentType : int
    {
        /// <summary>
        /// 现金 | 1
        /// </summary>
        Cash = 1,

        /// <summary>
        /// 积分 | 2
        /// </summary>
        Point = 2,

        /// <summary>
        /// 兑换码 | 4
        /// </summary>
        CDKey = 4,
    }
}
