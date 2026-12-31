using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.HGY
{
    public enum RewardType
    {
        [Description("游戏")]
        Game=1,
        [Description("积分")]
        Bonus =2,
        [Description("券")]
        Coupon =3,
        [Description("标签")]
        Tags =4,
        [Description("卡级")]
        CardLevel =5
    }


    public enum RewardResult
    {
        [Description("未奖励")]
        NotReward = 0,
        [Description("奖励成功")]
        Success = 1,
        [Description("奖励失败")]
        Fail =2,
        [Description("部分奖励成功")]
        PartSuccess =3
    }
}
