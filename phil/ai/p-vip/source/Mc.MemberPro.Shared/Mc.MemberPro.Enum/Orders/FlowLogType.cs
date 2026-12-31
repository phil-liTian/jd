using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 流水日志类别
    /// </summary>
    public enum FlowLogType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        /// <summary>
        /// 下单 | 1
        /// </summary>
        Order = 1,

        /// <summary>
        /// 退单 | 2
        /// </summary>
        OrderRefund = 2,
    }
}
