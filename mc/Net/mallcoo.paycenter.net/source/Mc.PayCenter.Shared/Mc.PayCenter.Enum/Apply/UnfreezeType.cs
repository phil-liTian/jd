using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.PayCenter.Enum.Apply
{
    /// <summary>
    /// 解冻类型
    /// </summary>
    public enum UnfreezeType : int
    {
        /// <summary>
        ///全资金解冻
        /// </summary>
        [Description("全资金解冻")]
        ALL = 1,

        /// <summary>
        ///补差解冻
        /// </summary>
        [Description("补差解冻")]
        Subsidy = 2,
        /// <summary>
        ///收款分账解冻
        /// </summary>
        [Description("收款分账解冻")]
        ShopPayment = 3,
        /// <summary>
        ///抽佣分账解冻
        /// </summary>
        [Description("抽佣分账解冻")]
        Commission = 4,
    }
}
