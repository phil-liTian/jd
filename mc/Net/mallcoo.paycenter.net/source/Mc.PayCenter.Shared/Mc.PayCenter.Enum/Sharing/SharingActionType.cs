using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 分账行为类型
    /// </summary>
    public enum SharingActionType : int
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
        ///商户手续费
        /// </summary>
        [Description("商户手续费")]
        MerchantCharge = 2,
        /// <summary>
        ///平台手续费
        /// </summary>
        [Description("平台手续费")]
        PlatformCharge = 3,
        /// <summary>
        ///第三方抽佣
        /// </summary>
        [Description("第三方抽佣")]
        Commission = 4,

        /// <summary>
        ///补差
        /// </summary>
        [Description("补差")]
        Subsidy = 5,
        /// <summary>
        ///资金清分
        /// </summary>
        [Description("资金清分")]
        FundClear = 6,
    }
}
