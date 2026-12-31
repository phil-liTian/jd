using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 完成状态
    /// </summary>
    [Description("完成状态")]
    public enum CompletionStatus : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 已完成
        /// </summary>
        [Description("已完成")]
        Completion = 1,

        /// <summary>
        /// 未完成
        /// </summary>
        [Description("未完成")]
        NotCompletion = 2,
    }
}
