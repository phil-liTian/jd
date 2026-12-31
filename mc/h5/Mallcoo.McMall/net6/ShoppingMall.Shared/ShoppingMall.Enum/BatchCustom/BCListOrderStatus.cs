using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 订单列表状态查询枚举
    /// </summary>
    public enum BCListOrderStatus
    {
        /// <summary>
        /// 全部订单 | 0
        /// </summary>
        All = 0,

        /// <summary>
        /// 待付款| 1
        /// </summary>
        UnPay = 1,

        /// <summary>
        /// 已支付| 2
        /// </summary>
        Payed = 2,

        /// <summary>
        /// 已生成订单 | 5
        /// </summary>
        Completed = 5,

        /// <summary>
        /// 售后 | 6
        /// </summary>
        Refund = 6,

        /// <summary>
        /// 已取消 | 99
        /// </summary>
        Cancel = 99,
    }
}
