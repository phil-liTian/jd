using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// 签到异常code（2051-2100）
    /// </summary>
    public enum CheckInCodeEnum
    {
        /// <summary>
        /// 积分统计数据不存在
        /// </summary>
        [Description("积分统计数据不存在")]
        CheckinActivityStatisticsIsNull=2051,
        /// <summary>
        /// 积分活动不存在
        /// </summary>
        [Description("积分活动不存在")]
        CheckinActivityIsNull=2052,
        /// <summary>
        /// 签到时间不在有效时间范围内
        /// </summary>
        [Description("签到时间不在有效时间范围内")]
        CheckTimeError=2053,
        /// <summary>
        ///今天已经签到
        /// </summary>
        [Description("今天已经签到")]
        HasCheckinToday=2054,
        /// <summary>
        /// 签到记录不存在
        /// </summary>
        [Description("签到记录不存在")]
        CheckinIsNull=2055,
        /// <summary>
        /// 签到奖励不存在
        /// </summary>
        [Description("签到奖励不存在")]
        CheckinRewardPlanIsNull =2056,
        /// <summary>
        /// 无权领取奖励
        /// </summary>
        [Description("无权领取奖励")]
        NoAccessGetReward =2057,
        /// <summary>
        /// 当前会员卡不存在可参与签到的会员卡中
        /// </summary>
        [Description("当前会员卡不能参与签到")]
        CurMemberCardNoCheckin = 2058,
        /// <summary>
        /// 不在签到定位范围内
        /// </summary>
        [Description("不在签到定位范围内")]
        CheckinPositionAreaDisabled = 2059,

    }
}
