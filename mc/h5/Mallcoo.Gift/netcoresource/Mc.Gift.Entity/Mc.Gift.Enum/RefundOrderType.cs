using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{

    /// <summary>
    /// 退款类型
    /// </summary>
    public enum RefundOrderType
    {
        /// <summary>
        /// 随意退
        /// </summary>
        [Description("随意退")]
        Randomly =1,

        /// <summary>
        /// 过期自动退
        /// </summary>
        [Description("过期自动退")]
        Automatic =2,
    }
}
