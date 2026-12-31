using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{

    /// <summary>
    /// 优惠类型
    /// </summary>
    public enum DiscountType
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("无意义")]
        None = 0,

        /// <summary>
        /// 积分
        /// </summary>
        [Description("积分")]
        Bonus = 1,

        /// <summary>
        /// 券
        /// </summary>
        [Description("券")]
        Coupon = 2,

        /// <summary>
        /// "
        /// </summary>
        [Description("权益")]
        Allowance = 3,

        /// <summary>
        /// 消费优惠
        /// </summary>
        [Description("消费优惠")]
        Consume = 4,

        /// <summary>
        /// 第三方特权
        /// </summary>
        [Description("第三方优惠")]
        ThirdPrivilege = 5,
    }
}
