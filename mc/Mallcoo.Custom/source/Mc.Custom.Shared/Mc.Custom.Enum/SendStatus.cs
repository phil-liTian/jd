using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum
{
    /// <summary>
    /// 发布状态
    /// </summary>
    public enum SendStatus
    {
        /// <summary>
        /// 未发送
        /// </summary>
        [Description("未发送")]
        UnSend = 0,

        /// <summary>
        /// 已发送
        /// </summary>
        [Description("已发送")]
        Sended = 1
    }
}
