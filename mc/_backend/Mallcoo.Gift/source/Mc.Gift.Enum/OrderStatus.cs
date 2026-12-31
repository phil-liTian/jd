using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 订单状态
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// 待支付
        /// </summary>
        [Description("待支付")]
        UnPay = -2,

        /// <summary>
        /// 订单成功
        /// </summary>
        [Description("订单成功")]
        Success = 1,

        /// <summary>
        /// 部分成功,即失败
        /// </summary>
        [Description("兑换失败")]
        PartialSucces = 0,

        /// <summary>
        /// 已关闭
        /// </summary>
        [Description("已关闭")]
        Failed = -1,

        /// <summary>
        /// 兑换中
        /// </summary>
        [Description("兑换中")]
        Exchanging = 2,

        /// <summary>
        /// 已支付
        /// </summary>
        [Description("已支付")]
        Payed = 3,

        /// <summary>
        /// 已取消
        /// </summary>
        [Description("已取消")]
        Cancelled = -3,

        /// <summary>
        /// 兑换失败
        /// </summary>
        [Description("兑换失败")]
        ExFailed = -4,
    }
}
