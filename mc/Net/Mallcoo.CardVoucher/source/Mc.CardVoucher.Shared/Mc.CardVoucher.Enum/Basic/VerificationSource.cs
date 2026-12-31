using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 核销来源(废弃)
    /// </summary>
    [Description("核销来源")]
    [Obsolete("废弃，换成了 Mc.CardVoucher.Enum.CouponChangeChannelV2")]
    public enum VerificationSource : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 猫管家|1
        /// </summary>
        [Description("猫管家")]
        MallManager = 1,

        /// <summary>
        /// 后台|2
        /// </summary>
        [Description("后台")]
        Backend = 2,

        /// <summary>
        /// 口令核销|3
        /// </summary>
        [Description("口令核销")]
        PassWord = 3,

        /// <summary>
        /// 系统|4
        /// </summary>
        [Description("系统")]
        System = 4,

        /// <summary>
        /// 停车|5
        /// </summary>
        [Description("停车")]
        Parking = 5,

        /// <summary>
        /// 开放平台|6
        /// </summary>
        [Description("开放平台")]
        OpenPlatform = 6,

        /// <summary>
        /// 团购|7
        /// </summary>
        [Description("团购")]
        Groupbuy = 7,

        /// <summary>
        /// 会员系统|8
        /// </summary>
        [Description("会员系统")]
        UserSystem = 8,
    }
}
