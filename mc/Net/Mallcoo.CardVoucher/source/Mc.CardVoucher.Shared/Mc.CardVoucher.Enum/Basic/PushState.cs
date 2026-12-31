using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 推送状态
    /// </summary>
    [Description("推送状态")]
    public enum PushState : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 等待中
        /// </summary>
        [Description("等待中")]
        Waited = 1,

        /// <summary>
        /// 已推送
        /// </summary>
        [Description("已推送")]
        Pushed = 2,
    }
}
