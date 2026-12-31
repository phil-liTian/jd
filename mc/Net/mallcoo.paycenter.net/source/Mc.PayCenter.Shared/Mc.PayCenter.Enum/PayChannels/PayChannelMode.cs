using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.PayChannels
{
    /// <summary>
    /// 支付通道模式
    /// </summary>
    public enum PayChannelMode
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// Url跳转
        /// </summary>
        [Description("直连支付通道")]
        Direct = 1,
        /// <summary>
        /// 平台支付通道
        /// </summary>
        [Description("平台型支付通道")]
        Platform = 2,
        /// <summary>
        ///平台型子支付通道
        /// </summary>
        [Description("平台型子支付通道")]
        PlatformSub = 3,
    }
}
