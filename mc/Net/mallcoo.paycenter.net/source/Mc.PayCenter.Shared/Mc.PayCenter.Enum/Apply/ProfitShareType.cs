using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账类型
    /// </summary>
    public enum ProfitShareType :int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///商户收款
        /// </summary>
        [Description("商户收款")]
        ShopPayment = 1,

        /// <summary>
        ///第三方抽佣
        /// </summary>
        [Description("第三方抽佣")]
        Commission = 2,
        /// <summary>
        ///交易手续费
        /// </summary>
        [Description("交易手续费")]
        TradeCharge = 3,
        /// <summary>
        ///资金清分
        /// </summary>
        [Description("资金清分")]
        FundClear = 4,
    }
}
