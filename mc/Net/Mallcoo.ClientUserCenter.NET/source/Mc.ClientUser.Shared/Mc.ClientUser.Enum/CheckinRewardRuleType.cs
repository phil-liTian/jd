using System.ComponentModel;

namespace Mc.ClientUser.Enum
{
    public enum CheckinRewardRuleType
    {
        /// <summary>
        /// 连续签到|0
        /// </summary>
        [Description("连续签到")]
        Continuity = 0,

        /// <summary>
        /// 累计签到|1
        /// </summary>
        [Description("累计签到")]
        Cumulative = 2
    }
}
