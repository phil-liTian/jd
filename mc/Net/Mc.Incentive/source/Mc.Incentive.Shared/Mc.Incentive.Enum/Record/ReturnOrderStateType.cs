using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 退单状态类型
    /// </summary>
    [Description("退单状态类型")]
    public enum ReturnOrderStateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 退单中|1
        /// </summary>
        [Description("退单中")]
        Process = 1,

        /// <summary>
        /// 退单成功|2
        /// </summary>
        [Description("退单成功")]
        ReturnSuccess = 2,

        /// <summary>
        /// 退单部分成功|3
        /// </summary>
        [Description("退单部分成功")]
        ReturnPartialSuccess = 3,

        /// <summary>
        /// 退单补差价|4
        /// </summary>
        [Description("退单补差价")]
        ReturnDifference = 4,

        /// <summary>
        /// 退单失败|5
        /// </summary>
        [Description("退单失败")]
        ReturnFail = 5,
    }
}
