using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 订单资金状态
    /// </summary>
    public enum OrderMoneyStatus
    {
        /// <summary>
        /// 等待支付
        /// </summary>
        WaitPay = 10,
        /// <summary>
        /// 支付成功
        /// </summary>
        Payed = 20,
        /// <summary>
        /// 等待退款
        /// </summary>
        WaitRefund = 30,
        /// <summary>
        /// 退款成功
        /// </summary>
        Refunded = 40,
    }
}
