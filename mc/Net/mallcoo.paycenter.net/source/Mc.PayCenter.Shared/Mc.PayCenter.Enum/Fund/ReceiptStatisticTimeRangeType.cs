using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 收入统计类型
    /// </summary>
    public enum ReceiptStatisticTimeRangeType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 累计
        /// </summary>
        [Description("累计")]
        Accumulate = 1,

        /// <summary>
        /// 本月
        /// </summary>
        [Description("本月")]
        CurrentMonth = 2,
    }
}
