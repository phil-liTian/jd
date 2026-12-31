using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    public enum CouponPlatformType
    {
        /// <summary>
        /// 猫酷券
        /// </summary>
        [Description("猫酷券")]
        MallcooCoupon = 1,

        /// <summary>
        /// 微信券
        /// </summary>
        [Description("微信券")]
        WeixinCoupon = 3,

        /// <summary>
        /// 武商券
        /// </summary>
        [Description("武商券")]
        WuShangCoupon = 5,

        /// <summary>
        /// 云闪付券
        /// </summary>
        [Description("云闪付券")]
        YunShanFuCoupon = 6,
    }
}
