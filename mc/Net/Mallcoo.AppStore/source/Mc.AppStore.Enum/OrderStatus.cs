using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.AppStore.Enum
{
    /// <summary>
    /// 订单状态枚举
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// 已过期|0
        /// </summary>
        [Description("已过期")]
        Expired = 0,

        /// <summary>
        /// 已付款|1
        /// </summary>
        [Description("已付款")]
        Payed = 1,

        /// <summary>
        /// 未付款|-1
        /// </summary>
        [Description("未付款")]
        NoPayed = -1,

        /// <summary>
        /// 已取消|-2
        /// </summary>
        [Description("已取消")]
        Cancel = -2
    }
}
