using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Enum
{
    /// <summary>
    /// 付费类型
    /// </summary>
    public enum CMSUserPayType
    {
        /// <summary>
        /// 未支付|0
        /// </summary>
        UnPay = 0,

        /// <summary>
        /// 已支付|1
        /// </summary>
        Pay = 1,

        /// <summary>
        /// 免费|2
        /// </summary>
        Free = 2
    }
}
