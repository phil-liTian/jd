using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupons.CouponComboine
{
    /// <summary>
    /// 订单状态
    /// </summary>
    public enum OrderStatus
    {
        None = 0,
        /// <summary>
        /// 核销成功
        /// </summary>
        [Description("核销成功")]
        Success=1,
        /// <summary>
        /// 核销失败
        /// </summary>
        [Description("核销失败")]
        Fail = 2,
        /// <summary>
        /// 已退单
        /// </summary>
        [Description("已退单")]
        Return = 3,
    }
}
