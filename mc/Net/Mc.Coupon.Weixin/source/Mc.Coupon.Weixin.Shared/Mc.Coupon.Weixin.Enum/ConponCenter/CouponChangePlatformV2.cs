using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Enum.ConponCenter
{
    /// <summary>
    /// 券变更平台
    /// </summary>
    [Description("券变更平台")]
    public enum CouponChangePlatformV2 : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        ///// <summary>
        ///// APP|1
        ///// </summary>
        //[Description("APP")]
        //APP = 1,

        /// <summary>
        /// Web端|2
        /// </summary>
        [Description("Web端")]
        Web = 2,

        /// <summary>
        /// 微信|3
        /// </summary>
        [Description("微信")]
        WiXin = 3,

        /// <summary>
        /// IOS APP|4
        /// </summary>
        [Description("IOS APP")]
        IOS = 4,

        /// <summary>
        /// Android APP|5
        /// </summary>
        [Description("Android APP")]
        Android = 5,

        /// <summary>
        /// 桌面程序|6
        /// </summary>
        [Description("桌面程序")]
        WinFrom = 6,

        /// <summary>
        /// 其它|7
        /// </summary>
        [Description("其它")]
        Other = 7,

        /// <summary>
        /// 支付宝 | 8
        /// </summary>
        [Description("支付宝")]
        AliPay = 8,

        /// <summary>
        /// 微信小程序 | 9
        /// </summary>
        [Description("微信小程序")]
        MiniWeixin = 9,
    }
}
