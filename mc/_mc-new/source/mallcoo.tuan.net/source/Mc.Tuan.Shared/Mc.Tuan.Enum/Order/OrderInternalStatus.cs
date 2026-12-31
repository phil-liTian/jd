using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 订单内部状态
    /// </summary>
    public enum OrderInternalStatus
    {
        /// <summary>
        /// 等待扣除货币
        /// </summary>
        WaitConsumeCurrency = 30,
        /// <summary>
        /// 货币扣除失败
        /// </summary>
        CurrencyConsumeFailed = 39,
        /// <summary>
        /// 货币成功扣除
        /// </summary>
        CurrencyConsumed = 40,


    }
}
