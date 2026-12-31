
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 签到奖励日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CheckinReward : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 签到活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }
        /// <summary>
        /// 签到ID
        /// </summary>
        public long CheckInID { get; set; }

        /// <summary>
        /// 签到奖励
        /// </summary>
        //public RewardPlan RewardPlan;
        /// <summary>
        /// 奖励计划ID
        /// </summary>
        public long RewardPlanID { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }
        #region 券奖励
        /// <summary>
        /// 券ID
        /// </summary>
        public long CardVoucherID { get; set; }
        #endregion
        #region 积分奖励
        /// <summary>
        /// 奖励值（积分）
        /// </summary>
        public double? Points { get; set; }
        #endregion
        #region 抽奖奖励
        /// <summary>
        /// 抽奖ID
        /// </summary>
        public long LotteryID { get; set; }
        /// <summary>
        /// 奖励次数
        /// </summary>
        public int LotteryCount { get; set; }
        /// <summary>
        /// 抽奖名称
        /// </summary>
        public string LotteryName { get; set; }
        /// <summary>
        /// 抽奖机会版本：2-新版2.0
        /// </summary>
        public int LotteryVersion { get; set; }
        /// <summary>
        /// 抽奖地址
        /// </summary>
        public string LotteryUrl { get; set; }
        /// <summary>
        /// 抽奖开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LotteryTimeBegin { get; set; }
        /// <summary>
        /// 抽奖结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LotteryTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 签到消息（例：签到成功！获赠5点会员积分。连续签到5天可获赠电影院观影券一张！）
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        ///发放状态  发放状态1：成功，2：失败
        /// </summary>
        public int GiveStatus { get; set; }
        /// <summary>
        /// 发放失败消息
        /// </summary>
        public string GiveFailMsg { get; set; }

        /// <summary>
        ///记录创建时间（领取时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public CheckinReward()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            GiveStatus = 1;
        }
    }
}
