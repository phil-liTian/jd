using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账退款类型
    /// </summary>
    public enum ShareProfitReturnType :int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///商户收款
        /// </summary>
        [Description("商户收款退回")]
        ShopPayment = 1,

        /// <summary>
        ///第三方抽佣
        /// </summary>
        [Description("第三方抽佣退款")]
        Commission = 2,
        /// <summary>
        ///交易手续费
        /// </summary>
        [Description("交易手续费退款")]
        TradeCharge = 3,

        /// <summary>
        ///资金清分
        /// </summary>
        [Description("资金清分")]
        FundClear = 4,
    }
}
