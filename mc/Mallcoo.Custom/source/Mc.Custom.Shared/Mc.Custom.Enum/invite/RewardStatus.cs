using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum
{
    public enum RewardStatus
    {
        [Description("未奖励")]
        NotReward = 1,


        [Description("发放成功")]
        Success = 2,

        [Description("部分成功")]
        PartialSuccess = 3,

        [Description("等待发放")]
        WaitReward = 4,


        [Description("发放失败")]
        Fail = -2,
    }
}
