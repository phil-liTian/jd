using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupon
{
    /// <summary>
    /// 海鼎礼品兑换状态-奇数位为正常状态，偶数位为非正常状态
    /// </summary>
    public enum XYTGHGiftCouponHDExchangeStatus
    {
        none = 0,
        ///// <summary>
        ///// 兑换接口调用异常
        ///// </summary>
        //[Description("兑换接口调用异常")]
        //ExchangeAPIError = -1,
        ///// <summary>
        ///// 核销接口调用异常
        ///// </summary>
        //[Description("核销接口调用异常")]
        //FinishAPIError = -2,
        /// <summary>
        /// 兑换成功
        /// </summary>
        [Description("兑换成功")]
        ExchangeSuccess = 1,
        /// <summary>
        /// 兑换失败
        /// </summary>
        [Description("兑换失败")]
        ExchangeFaild = 2,
        /// <summary>
        /// 核销成功
        /// </summary>
        [Description("核销成功")]
        FinishSuccess = 3,
        /// <summary>
        /// 核销失败
        /// </summary>
        [Description("核销失败")]
        FinishFaild = 4
    }
}
