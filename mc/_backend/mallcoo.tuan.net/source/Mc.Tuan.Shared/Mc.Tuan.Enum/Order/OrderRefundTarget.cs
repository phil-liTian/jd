using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Enum
{
    public enum OrderRefundTarget
    {
        /// <summary>
        /// 支付渠道（原路退款）
        /// </summary>
        PayChannel = 0,
        /// <summary>
        /// 手动退款
        /// </summary>
        Manual = 1,
    }
}
