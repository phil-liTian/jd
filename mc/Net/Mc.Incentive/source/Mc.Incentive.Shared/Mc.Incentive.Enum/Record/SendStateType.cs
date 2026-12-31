using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum
{
    /// <summary>
    /// 发送状态
    /// </summary>
    [Description("发送状态")]
    public enum SendStateType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 等待发送|1
        /// </summary>
        [Description("等待发送")]
        SendWait = 1,

        /// <summary>
        /// 发放成功|2
        /// </summary>
        [Description("发放成功")]
        SendSuccess = 2,

        /// <summary>
        /// 发放失败|3
        /// </summary>
        [Description("发放失败")]
        SendFail = 3,
    }
}
