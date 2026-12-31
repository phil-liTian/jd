using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 领取状态
    /// </summary>
    [Description("领取状态")]
    public enum ReceiveState : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 已领取
        /// </summary>
        [Description("已领取")]
        Receive = 1,

        /// <summary>
        /// 未领取
        /// </summary>
        [Description("未领取")]
        NotReceive = 2,
    }
}
