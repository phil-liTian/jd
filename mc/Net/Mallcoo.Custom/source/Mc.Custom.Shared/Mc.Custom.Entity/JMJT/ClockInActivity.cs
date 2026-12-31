using Mc.Custom.Enum.JMJT;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.JMJT
{
    /// <summary>
    /// 金茂集团签到活动配置
    /// </summary>
    public class ClockInActivity: LBaseMPEntity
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Begin { get; set; }
        /// <summary>
        /// 活动周期[结束时间]
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime End
        {get;set;
        }
        /// <summary>
        /// 活动阶段（未开始/进行中/已结束【根据周期自动计算】）
        /// </summary>
        [BsonIgnore]
        public ActivityStatus status
        {
            get
            {
                DateTime now = DateTime.Now;
                if (now < Begin)
                {
                    return ActivityStatus.未开始;
                }
                if (now >= Begin&&now<End)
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
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }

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
        /// 抽奖机会
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }




    }
}
