using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.AppStore.Enum
{
    /// <summary>
    /// 结算状态
    /// </summary>
    public enum SettlementStatus
    {
        /// <summary>
        /// 已结算
        /// </summary>
        [Description("已结算")]
        Settled = 1,

        /// <summary>
        /// 未结算
        /// </summary>
        [Description("未结算")]
        UnSettled = -1,
    }
}
