using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 订单状态
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// 待支付 | 1
        /// </summary>
        [Description("待支付")]
        Unpay = 1,

        /// <summary>
        /// 已支付 / 订单完成 | 2
        /// </summary>
        [Description("订单完成")]
        Payed = 2,

        /// <summary>
        /// 订单关闭(用户手动关闭)|3
        /// </summary>
        [Description("订单关闭")]
        User_Close = 3,

        /// <summary>
        /// 订单关闭(系统自动关闭)|4
        /// </summary>
        [Description("订单关闭")]
        System_Close = 4,

        /// <summary>
        /// 订单失效|5
        /// </summary>
        [Description("订单失效")]
        Invalid = 5,

    }
}
