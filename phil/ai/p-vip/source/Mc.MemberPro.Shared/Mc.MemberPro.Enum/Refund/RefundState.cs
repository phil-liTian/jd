using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 退款状态
    /// </summary>
    [Description("退款状态")]
    public enum RefundState
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 未退款 | 1
        /// </summary>
        [Description("未退款")]
        NeverRefund = 1,

        /// <summary>
        /// 退款中 | 2
        /// </summary>
        [Description("退款中")]
        Refunding = 2,

        /// <summary>
        /// 退款成功 | 3
        /// </summary>
        [Description("退款成功")]
        Success = 3,

        /// <summary>
        /// 退款失败 | 4
        /// </summary>
        [Description("退款失败")]
        Fail = 4,
    }
}
