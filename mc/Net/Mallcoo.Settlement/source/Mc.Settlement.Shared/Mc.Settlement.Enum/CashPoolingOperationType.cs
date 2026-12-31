using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Settlement.Enum
{
    /// <summary>
    /// 操作类型
    /// </summary>
    public enum CashPoolingOperationType
    {
        /// <summary>
        /// 充值
        /// </summary>
        [Description("充值")]
        Recharge = 1,
        /// <summary>
        /// 提现
        /// </summary>
        [Description("提现")]
        Cashout = 2,
    }
}
