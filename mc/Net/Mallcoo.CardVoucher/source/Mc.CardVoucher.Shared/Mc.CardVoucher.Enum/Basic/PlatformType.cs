using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券平台类别枚举（与Mc.CouponCenter.Enum.PlatformType 保持一致）
    /// </summary>
    [Description("券平台类别")]
    public enum PlatformType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 猫酷券 | 1
        /// 猫酷券 改名为 商场券
        /// </summary>
        [Description("商场券")]
        Mallcoo = 1,

        ///// <summary>
        ///// 印力券 | 2
        ///// </summary>
        //[Description("印力券")]
        //Yinli = 2,

        /// <summary>
        /// 微信券 | 3
        /// </summary>
        [Description("微信券")]
        Weixin = 3,

        ///// <summary>
        ///// 支付宝券 | 4
        ///// </summary>
        //[Description("支付宝券")]
        //Alipay = 4,

        /// <summary>
        /// 武商券 | 5
        /// </summary>
        [Description("武商券")]
        WuShang = 5,

        /// <summary>
        /// 云闪付券 | 6
        /// </summary>
        [Description("云闪付券")]
        YunShanFu = 6,

        /// <summary>
        /// 昂捷券 | 7
        /// </summary>
        [Description("昂捷券")]
        Enjoyit = 7,

        /// <summary>
        /// 科传券 | 8
        /// </summary>
        [Description("科传券")]
        KeChuan = 8,

        /// <summary>
        /// 宜家券 | 9
        /// </summary>
        [Description("宜家券")]
        Ikea = 9,
    }
}
