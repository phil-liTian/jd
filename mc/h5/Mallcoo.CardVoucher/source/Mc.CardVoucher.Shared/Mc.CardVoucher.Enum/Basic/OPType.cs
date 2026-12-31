using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 领取平台类型
    /// </summary>
    [Description("领取平台类型")]
    [Obsolete]
    public enum OPType : int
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
        WeiXin = 3,

        /// <summary>
        /// IOS|4
        /// </summary>
        [Description("IOS")]
        IOS = 4,

        /// <summary>
        /// 安卓|5
        /// </summary>
        [Description("安卓")]
        Android = 5,

        ///// <summary>
        ///// 猫管家|6
        ///// </summary>
        //[Description("猫管家")]
        //CatButler = 6,

        ///// <summary>
        ///// 后台发券|7
        ///// </summary>
        //[Description("后台发券")]
        //MP = 7,

        ///// <summary>
        ///// 第三方开放平台|8
        ///// </summary>
        //[Description("第三方开放平台")]
        //OpenPlatform = 8,
    }
}
