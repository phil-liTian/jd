using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 券变更渠道(渠道代表业务类型)
    /// </summary>
    [Description("券变更渠道")]
    //[Obsolete("暂时不能使用", true)]
    public enum CouponChangeChannel : int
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
        MP = 2,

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
        /// C端用户-轻应用|7
        /// </summary>
        [Description("C端用户-轻应用")]
        Client_Lapp = 7,

        /// <summary>
        /// C端用户-微信|8
        /// </summary>
        [Description("C端用户-微信")]
        Client_WX = 8,

        /// <summary>
        /// 会员系统|9
        /// </summary>
        [Description("会员系统")]
        UserSystem = 9,

        /// <summary>
        /// 团购|10
        /// </summary>
        [Description("团购")]
        Groupbuy = 10,

        /// <summary>
        /// C端用户-苹果|11
        /// </summary>
        [Description("C端用户-苹果")]
        Client_IOS = 11,
    }
}
