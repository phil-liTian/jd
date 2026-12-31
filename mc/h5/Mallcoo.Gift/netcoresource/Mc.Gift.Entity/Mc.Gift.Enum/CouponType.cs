using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 券类型
    /// </summary>
    public enum CouponType
    {
        /// <summary>
        /// 猫酷券
        /// </summary>
        [Description("猫酷券")]
        MallCooCoupon = 0,

        /// <summary>
        /// 口碑券
        /// </summary>
        [Description("口碑券")]
        KouBeiCoupon = 1
    }
}
