using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum MiniAppType
    {
        /// <summary>
        /// None
        /// </summary>
        [Description("None")]
        None = 0,

        /// <summary>
        /// 微信小程序
        /// </summary>
        [Description("微信小程序")]
        WxMini = 1,

        /// <summary>
        /// 支付宝小程序
        /// </summary>
        [Description("支付宝小程序")]
        AliMini = 2,

        /// <summary>
        /// 云闪付小程序
        /// </summary>
        [Description("云闪付小程序")]
        YunshanfuMini = 3,
    }
}
