using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 排号平台枚举
    /// </summary>
    public enum QueuePlatForm
    {
        /// <summary>
        /// 猫酷 | 0
        /// </summary>
        MallCoo = 0,

        /// <summary>
        /// 美味不用等 | 2
        /// </summary>
        [Description("meiweibuyongdeng")]
        MeiWeiBuYongDeng = 2,
    }
}
