using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券有效期的周期类别
    /// </summary>
    [Description("相对有效期周期类别")]
    public enum DateCycleType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 当周 | 1
        /// </summary>
        [Description("当周")]
        ThisWeek = 1,

        /// <summary>
        /// 当月 | 2
        /// </summary>
        [Description("当月")]
        ThisMonth = 2,

        /// <summary>
        /// 当年 | 3
        /// </summary>
        [Description("当年")]
        ThisYear = 3,

    }
}
