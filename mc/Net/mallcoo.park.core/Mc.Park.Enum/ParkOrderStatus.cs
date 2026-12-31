using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 车场订单状态 
    /// 从原车场订单状态拆出
    /// add by wulefu 2018-04-19
    /// </summary>
    public enum ParkOrderStatus
    {
        /// <summary>
        /// 待支付|1
        /// </summary>
        [Description("待支付")]
        WaitPay = 1,

        /// <summary>
        /// 已支付|2
        /// </summary>
        [Description("已支付")]
        Payed = 2,

        /// <summary>
        /// 交易成功|3
        /// </summary>
        [Description("交易成功")]
        Success = 3,

        /// <summary>
        /// 交易失败|4
        /// </summary>
        [Description("交易失败")]
        Fail = 4,

    }
}
