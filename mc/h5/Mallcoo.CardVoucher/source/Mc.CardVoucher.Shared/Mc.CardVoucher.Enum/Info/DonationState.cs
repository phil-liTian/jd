using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 转赠状态
    /// </summary>
    [Description("转赠状态")]
    public enum DonationState
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 待领取 | 1
        /// </summary>
        [Description("待领取")]
        UnReceive = 1,

        /// <summary>
        /// 已领取 | 2
        /// </summary>
        [Description("已领取")]
        Receive = 2,
    }
}
