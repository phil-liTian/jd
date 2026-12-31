using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 订单项
    /// </summary>
    public  enum GiftOrderItemStatus
    {
        /// <summary>
        /// 正常
        /// </summary>
        [Description("正常")]
        Normal = 1,

        /// <summary>
        /// 审核中
        /// </summary>
        [Description("退款审核中")]
        Auditing = 10,

        /// <summary>
        /// 退款中
        /// </summary>
        [Description("退款中")]
        WaitRefund = 50,

        /// <summary>
        /// 已退款（退款成功）
        /// </summary>
        [Description("已退款")]
        Refunded = 60,

    }
}
