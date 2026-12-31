using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 用户登录方式
    /// </summary>
    public enum UserLoginWays
    {
        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = 0,
        /// <summary>
        /// 网站
        /// </summary>
        [Description("网站")]
        Web=1,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        Weixin = 2,
        /// <summary>
        /// 微信小程序
        /// </summary>
        [Description("微信小程序")]
        MiniWeixin = 3,
        /// <summary>
        /// 第三方
        /// </summary>
        [Description("第三方")]
        Third=4,
        /// <summary>
        /// 支付宝小程序
        /// </summary>
        [Description("支付宝小程序")]
        AliPayMini = 5,
        /// <summary>
        /// 云闪付小程序
        /// </summary>
        [Description("云闪付小程序")]
        YunShanFu =6,
        /// <summary>
        /// 分销App
        /// </summary>
        [Description("分销App")]
        DistributionApp = 7,
        /// <summary>
        /// 抖音小程序
        /// </summary>
        [Description("抖音小程序")]
        DouYin = 8
    }
}
