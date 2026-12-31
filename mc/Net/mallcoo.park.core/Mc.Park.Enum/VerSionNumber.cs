using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 车场版本切换
    /// </summary>
    public enum VerSionNumber
    {
        /// <summary>
        /// 2.0版本
        /// </summary>
        [Description("2.0版本")]
        VerSion_2 = 0,

        /// <summary>
        /// 3.0版本
        /// </summary>
        [Description("3.0版本")]
        VerSion_3 = 1,
    }
}
