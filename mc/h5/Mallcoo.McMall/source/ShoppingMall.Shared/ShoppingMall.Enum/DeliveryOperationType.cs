using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 提货券操作类型
    /// </summary>
    public enum DeliveryOperationType
    {
        /// <summary>
        /// 验证提货券
        /// </summary>
        [Description("验证提货券")]
        VerifyCoupon = 2,

        /// <summary>
        /// 已超时,自动退款中
        /// </summary>
        [Description("已超时,自动退款中")]
        AutoRefunding= 10,

        /// <summary>
        /// 已超时,自动退款完成
        /// </summary>
        [Description("已超时,自动退款完成")]
        AutoRefunded = 11,

        /// <summary>
        /// 已超时,自动交易完成
        /// </summary>
        [Description("已超时,自动交易完成")]
        AutoComplete = 12,


    }
}
