using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 权益状态
    /// </summary>
    public enum RightsStatus
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        NIL = 0,

        /// <summary>
        /// 未使用
        /// </summary>
        [Description("未使用")]
        Normal = 1,

        /// <summary>
        /// 已使用
        /// </summary>
        [Description("已使用")]
        Used = 2,

        /// <summary>
        /// 已退回
        /// </summary>
        [Description("已退回(过期)")]
        Returned = 3,

        /// <summary>
        /// 缴费失败退回
        /// </summary>
        [Description("已退回(缴费失败)")]
        FailReturned = 4,
    }
}
