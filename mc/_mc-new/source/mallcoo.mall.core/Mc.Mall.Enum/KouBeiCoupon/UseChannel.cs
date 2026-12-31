using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.KouBeiCoupon
{
    /// <summary>
    /// 核销渠道
    /// </summary>
    public enum UseChannel
    {
        /// <summary>
        /// 猫管家|1
        /// </summary>
        [Description("猫管家")]
        Mall_Manager = 1,
        /// <summary>
        /// 后台|2
        /// </summary>
        [Description("后台")]
        Backend = 2,
        /// <summary>
        /// 口碑|3
        /// </summary>
        [Description("口碑")]
        KouBei = 3
    }
}
