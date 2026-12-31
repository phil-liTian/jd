using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 订单发送状态
    /// </summary>
    [Description("订单发送状态")]
    public enum OrderSendStateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 待发放|1
        /// </summary>
        [Description("待发放")]
        SendLater = 1,

        /// <summary>
        /// 发放中|2
        /// </summary>
        [Description("发放中")]
        Sending = 2,

        /// <summary>
        /// 全部成功|3
        /// </summary>
        [Description("全部成功")]
        SendSuccess = 3,

        /// <summary>
        /// 发放失败|4
        /// </summary>
        [Description("发放失败")]
        SendFail = 4,

        /// <summary>
        /// 部分成功
        /// </summary>
        [Description("部分成功")]
        PartialSuccess = 5,
    }
}
