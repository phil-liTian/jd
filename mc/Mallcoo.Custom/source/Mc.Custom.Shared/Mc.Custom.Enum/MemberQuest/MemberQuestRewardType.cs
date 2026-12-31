using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.MemberQuest
{
    /// <summary>
    /// 会员任务奖励类型
    /// </summary>
    public enum MemberQuestRewardType
    {
        /// <summary>
        /// 无
        /// </summary>
        None = 0,
        /// <summary>
        /// 积分
        /// </summary>
        Bonus = 1,
        /// <summary>
        /// 券
        /// </summary>
        Coupon = 2,
        /// <summary>
        /// 抽奖
        /// </summary>
        Game = 3,
        ///// <summary>
        ///// IMS自动发放
        ///// </summary>
        //IMSAuto = 4
    }
}
