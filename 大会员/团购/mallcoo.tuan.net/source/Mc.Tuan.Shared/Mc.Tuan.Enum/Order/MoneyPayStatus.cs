using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 订单支付状态
    /// </summary>
    public enum MoneyPayStatus
    {
        /// <summary>
        /// 等待支付
        /// </summary>
        WaitPay = 10,
        /// <summary>
        /// 支付成功
        /// </summary>
        Payed = 20,
    }
}
