using Mc.Custom.Enum.JMJT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.JMJT
{
    public class ActivityResponse
    {
        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 页面背景图片
        /// </summary>
        public string BackgroundPicture { get; set; }
        /// <summary>
        /// 活动周期[开始时间]
        /// </summary>
        public DateTime Begin { get; set; }
        /// <summary>
        /// 活动周期[结束时间]
        /// </summary>
        public DateTime End
        {
            get; set;
        }
        /// <summary>
        /// 活动阶段（未开始/进行中/已结束【根据周期自动计算】）
        /// </summary>
        public ActivityStatus status
        {
            get
            {
                DateTime now = DateTime.Now;
                if (now < Begin)
                {
                    return ActivityStatus.未开始;
                }
                if (now >= Begin && now < End)
                {
                    return ActivityStatus.进行中;
                }
                if (now >= End)
                {
                    return ActivityStatus.已结束;
                }
                return ActivityStatus.None;
            }
        }
        /// <summary>
        /// 打卡点数（打卡点添加删除时变更）
        /// </summary>
        public int PunchPointCount { get; set; }
        /// <summary>
        /// 活动参与方式说明
        /// </summary>
        public string ActivityDescription { get; set; }
        /// <summary>
        /// 是否包含奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 是否包含积分奖励
        /// </summary>
        public bool IsPointsReward { get; set; }
        /// <summary>
        /// 奖励积分数额
        /// </summary>
        public int Points { get; set; } = 0;
        /// <summary>
        /// 是否包含抽奖机会
        /// </summary>
        public bool Islottery { get; set; }
        /// <summary>
        /// 打卡进度百分比
        /// </summary>
        public string Percentage { get; set; }

        /// <summary>
        /// 奖励下发状态
        /// 1未下发、2下发完成
        /// </summary>
        public int RewardStatus { get; set; }

        /// <summary>
        /// 抽奖机会
        /// </summary>
        public List<RewardGameReponse> RewardGameList { get; set; }
        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCouponReponse> CouponRuleList { get; set; }

        public List<ClockInPalceReponse> clockInPalces { get; set; }

        /// <summary>
        /// 打卡会员选择的奖励
        /// 1[积分]2[券]3[抽奖机会]
        /// 默认为0 未选择
        /// </summary>
        public int? RewardType { get; set; }
    }


    public class RewardGameReponse
    {

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }
        /// <summary>
        /// 游戏id
        /// </summary>
        public long Id { get; set; }
    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCouponReponse
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }
        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }
        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }
    }
    public class ClockInPalceReponse
    {
        /// <summary>
        /// 打卡点名称
        /// </summary>
        public string ClockIn { get; set; }
        /// <summary>
        /// 打卡点地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// icon图片
        /// </summary>
        public string iconImg { get; set; }

        /// <summary>
        /// 是否已签到
        /// </summary>
        public bool Checked { get; set; }
    }
}
