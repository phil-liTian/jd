using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    /// <summary>
    /// 退款流程
    /// </summary>
    public enum OrderRefundFlow
    {
        /// <summary>
        /// 团购手动退款
        /// </summary>
        TuanManual = 0,
        /// <summary>
        /// 支付中心自动退款
        /// </summary>
        PayCenter = 1,
        /// <summary>
        /// 支付中心手动退款
        /// </summary>
        PayCenterManual = 2,
        /// <summary>
        /// 全积分退积分
        /// </summary>
        FullScore = 3,
    }
}
