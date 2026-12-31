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
    public enum ListOrderStatus
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 全部订单 | 1
        /// </summary>
        All = 1,

        /// <summary>
        /// 待付款| 2
        /// </summary>
        UnPay = 2,

        /// <summary>
        /// 待发货 | 3
        /// </summary>
        UnSend = 3,

        /// <summary>
        /// 待收货 | 4
        /// </summary>
        Send = 4,

        /// <summary>
        /// 已完成 | 5
        /// </summary>
        Accomplished = 5,

        /// <summary>
        /// 售后 | 6
        /// </summary>
        Refund = 6
    }
}
