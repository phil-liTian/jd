using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 新能员类型
    /// </summary>
    public enum CarType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None = 0,

        /// <summary>
        ///纯电
        /// </summary>
        [Description("纯电")]
        BEV = 1,
        /// <summary>
        /// 混动
        /// </summary>
        [Description("混动")]
        HEV = 2,
    }
}
