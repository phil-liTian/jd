using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Custom.Enum
{
    public enum NoCarStatus
    {

        [Description("进场")]
        ComeIn = 1,

        [Description("出场")]
        ComeOut = 2
    }


    /// <summary>
    /// 出场状态
    /// </summary>
    public enum NoCarOutStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        UnKnow = 0,

        /// <summary>
        /// 未出场
        /// </summary>
        [Description("未出场")]
        In = 1,

        /// <summary>
        /// 已出场
        /// </summary>
        [Description("已出场")]
        Out = 2
    }
}
