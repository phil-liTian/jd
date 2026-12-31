using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 开放平台
    /// </summary>
    public enum PlatForm
    {
        /// <summary>
        /// 微信开放平台
        /// </summary>
        WeiXin = 1,
        /// <summary>
        /// 阿里开放平台
        /// </summary>
        Ali = 2,


        /// <summary>
        /// 微信开放平台小程序
        /// </summary>
        WeixinMini = 11,

        /// <summary>
        /// 自定义时不需要选择平台
        /// </summary>
        None=0,

        /// <summary>
        /// 支付宝小程序
        /// </summary>
        AliPayMini=12,

        /// <summary>
        /// 云闪付小程序
        /// </summary>
        YunShanFuMini = 13,
        /// <summary>
        /// 抖音小程序
        /// </summary>
        TiktokMini = 14,
    }
}
