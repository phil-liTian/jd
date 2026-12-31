using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    public enum RewardType
    {
        /// <summary>
        /// 积分奖励
        /// </summary>
        [Description("积分奖励")]
        Bonus = 1,
        /// <summary>
        /// 券奖励
        /// </summary>
        [Description("券奖励")]
        CardVoucher = 2,
        /// <summary>
        /// 抽奖奖励
        /// </summary>
        [Description("抽奖奖励")]
        Lottery =3,
    }
}
