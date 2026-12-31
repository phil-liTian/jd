using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 订单状态类型
    /// </summary>
    [Description("订单状态类型")]
    public enum OrderStateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 下单成功|1
        /// </summary>
        [Description("下单成功")]
        Success = 1,

        /// <summary>
        /// 等待系统处理|2
        /// </summary>
        [Description("等待系统处理")]
        ProcessWait = 2,

        /// <summary>
        /// 系统处理中|3
        /// </summary>
        [Description("系统处理中")]
        Processing = 3,

        /// <summary>
        /// 下单失败|4
        /// </summary>
        [Description("下单失败")]
        Fail = 4,
    }
}
