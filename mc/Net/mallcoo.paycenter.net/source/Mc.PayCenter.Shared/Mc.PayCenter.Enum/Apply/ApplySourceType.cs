using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 申请来源
    /// </summary>
    public enum ApplySourceType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 网站
        /// </summary>
        [Description("网站")]
        Web = 1,
        /// <summary>
        /// 猫管家小程序
        /// </summary>
        [Description("猫管家小程序")]
        MallMiniWeixin = 2,
        /// <summary>
        /// 微信小程序
        /// </summary>
        [Description("小程序")]
        MiniWeixin = 3,

    }
}
