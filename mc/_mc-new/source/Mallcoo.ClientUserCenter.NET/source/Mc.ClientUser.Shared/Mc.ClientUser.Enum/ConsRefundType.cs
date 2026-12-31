using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 退单状态
    /// </summary>
    public enum ConsRefundType
    { 
        /// <summary>
        /// 未退单
        /// </summary>
        UnRefund=1,
        /// <summary>
        /// 退单中
        /// </summary>
        Refunding=2,
        /// <summary>
        /// 退单完成
        /// </summary>
        Refunded=3,
    }
}
