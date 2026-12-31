using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    public enum TradePipelineType
    {
        /// <summary>
        /// 付款 | 1
        /// </summary>
        [Description("付款")]
        Pay = 1,
            
        /// <summary>
        /// 退款（流程失败，自动退款） | 2
        /// </summary>
        [Description("退款（流程失败，自动退款）")]
        Auto_Refund = 2,
    }
}
