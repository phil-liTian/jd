using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Enum
{
    /// <summary>
    ///消息通知方式枚举
    /// </summary>
    public enum MsgNotifyType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 小程序消息
        /// </summary>
        [Description("小程序消息")]
        WxMini = 1,

        /// <summary>
        /// 图文消息
        /// </summary>
        [Description("图文消息")]
        ImageText = 2
    }
}
