using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Invite.Enum
{
    public enum RewardType
    {
        [Description("积分")]
        Bonus = 1,

        [Description("抽奖机会")]
        Game = 2,

        [Description("券")]
        Coupon=3,

        [Description("团购")]
        Tuan =4,

        [Description("满赠")]
        Manzeng = 5,


    }


    public enum RewardChannel
    {
        [Description("消费")]
        Conusme = 1,

        [Description("会员等级")]
        CardLevel = 2,

        [Description("生日特权")]
        Birthday = 3,
    }
}
