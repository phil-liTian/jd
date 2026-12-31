using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 订单内部退款状态
    /// </summary>
    public enum OrderInternalRefundStatus
    {
        None = 0,
        /// <summary>
        /// 支付中心退款单已创建
        /// </summary>
        RefundOrderCreated = 1,
        ///// <summary>
        ///// 等待退回货币
        ///// </summary>
        //WaitReturnCurrency = 30,
        ///// <summary>
        ///// 等待退现金
        ///// </summary>
        //WaitRefund = 40,
        ///// <summary>
        ///// 等待扣除货币
        ///// </summary>
        //WaitConsumeCurrency = 50,
        ///// <summary>
        ///// 结束
        ///// </summary>
        //End = 100
    }
}
