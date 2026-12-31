using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 订单购买方式
    /// </summary>
    public enum BuyTheWayType
    {
        /// <summary>
        /// 线上购买 | 1
        /// </summary>
        [Description("线上购买")]
        OnLine_Pay = 1,

        /// <summary>
        /// 兑换码 | 2
        /// </summary>
        [Description("兑换码兑换")]
        CDKey = 2,
    }
}
