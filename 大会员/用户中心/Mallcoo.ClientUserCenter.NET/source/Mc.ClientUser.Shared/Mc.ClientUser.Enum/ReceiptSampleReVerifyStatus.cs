using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 小票抽样复审状态
    /// </summary>
    public enum ReceiptSampleReVerifyStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 正确
        /// </summary>
        [Description("正确")]
        Right = 1,
        /// <summary>
        /// 错误
        /// </summary>
        [Description("错误")]
        Error = 2
    }
}
