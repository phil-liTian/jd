using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 后台发券对象
    /// </summary>
    [Description("后台发券对象")]
    public enum MPSendCouponObject : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 会员卡级别|1
        /// </summary>
        [Description("会员卡级别")]
        MemberCard = 1,

        /// <summary>
        /// 消费金额|2
        /// </summary>
        [Description("消费金额")]
        ConsumeMoney = 2,

        /// <summary>
        /// 积分|3
        /// </summary>
        [Description("积分")]
        Points = 3,

        /// <summary>
        /// 自定义|4
        /// </summary>
        [Description("自定义")]
        Custom = 4,
    }
}
