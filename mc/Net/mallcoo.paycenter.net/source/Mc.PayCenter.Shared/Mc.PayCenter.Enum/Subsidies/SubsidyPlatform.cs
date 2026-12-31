using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 资金使用平台
    /// </summary>
    public enum SubsidyPlatform
    {
        /// <summary>
        /// none
        /// </summary>
        [Description("none")]
        None,

        /// <summary>
        /// 微信资金池
        /// </summary>
        [Description("微信资金池")]
        WechatFundPool = 1,
    }
}
