using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Enum
{
    /// <summary>
    /// 权益发放类型枚举
    /// </summary>
    public enum PrivilegeGrantType
    {
        /// <summary>
        /// 自动化营销发放 | 1
        /// </summary>
        [Description("自动化营销发放")]
        Marketing_Automation_Grant = 1,

        /// <summary>
        /// 线下付款优惠 | 2
        /// </summary>
        [Description("线下付款优惠")]
        OffLine_Pay_Discounts = 2,

        /// <summary>
        /// 券 | 3
        /// </summary>
        [Description("券")]
        Coupon = 3,

        /// <summary>
        /// 积分 | 4
        /// </summary>
        [Description("积分")]
        Point = 4,

        /// <summary>
        /// 红包 | 5
        /// </summary>
        [Description("红包")]
        RedPacket = 5,

        /// <summary>
        /// 消费多倍积分 | 6
        /// </summary>
        [Description("消费多倍积分")]
        Consume_Double_Point = 6,

        /// <summary>
        /// 其它 | 30
        /// </summary>
        [Description("其它")]
        Other = 30,
    }
}
