using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 退货状态类型
    /// </summary>
    [Description("退货状态类型")]
    public enum ReturnStateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 等待退货|1
        /// </summary>
        [Description("等待退货")]
        ReturnWait = 1,

        /// <summary>
        /// 退货成功|2
        /// </summary>
        [Description("退货成功")]
        ReturnSuccess = 2,

        /// <summary>
        /// 退货失败|3
        /// </summary>
        [Description("退货失败")]
        ReturnFail = 3,
    }
}
