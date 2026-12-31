using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum.Other
{
    /// <summary>
    /// 交易类别
    /// </summary>
    public enum TransactionType : int
    {
        /// <summary>
        /// 订单提交（RID关联IncentiveOrder表的ID）|1
        /// </summary>
        OrderSubmit = 1,

        /// <summary>
        /// 用户手动领取赠品
        /// </summary>
        HandSend_Lapp = 2,

        /// <summary>
        /// MP手动领取赠品
        /// </summary>
        HandSend_MP = 2,
    }
}
