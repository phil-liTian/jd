using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 流水单类别枚举
    /// </summary>
    public enum TradePipelineType : int
    {
        /// <summary>
        /// 付款 | 1
        /// </summary>
        [Description("付款")]
        Pay = 1,

        /// <summary>
        /// 退款（用户申请退款） | 2
        /// </summary>
        [Description("退款（用户申请退款）")]
        ManualRefund = 2,

        /// <summary>
        /// 退款（流程失败，自动退款） | 3
        /// </summary>
        [Description("退款（流程失败，自动退款）")]
        AutoRefund = 3,
    }
}
