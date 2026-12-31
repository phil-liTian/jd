using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 小票动作状态(暂时为抽样复审)
    /// </summary>
    public enum ReceiptActionStatus
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 抽样复审
        /// </summary>
        [Description("抽样复审")]
        SampleReVerify = 1,
    }
}
