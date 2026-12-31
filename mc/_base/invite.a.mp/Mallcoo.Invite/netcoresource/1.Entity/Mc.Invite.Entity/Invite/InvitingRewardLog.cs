
using Mc.Invite.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Entity.Invite
{
    /// <summary>
    /// 邀请奖励记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InvitingRewardLog : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 邀请活动 奖励规则唯一编码（阶梯奖励所用）
        /// </summary>
        public string InviteRewardRuleNo { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviteUID { get; set; }

        /// <summary>
        /// 邀请人手机号
        /// </summary>
        public string InviteMobile { get; set; }

        /// <summary>
        /// 邀请记录ID集合
        /// </summary>
        public List<long> RecordIDList { get; set; }

        /// <summary>
        /// 当前邀请数量
        /// </summary>
        public int InviteCount { get; set; }

        /// <summary>
        /// 是否已奖励
        /// </summary>
        public bool IsReward { get; set; }

        /// <summary>
        /// 奖励记录日志
        /// </summary>
        public List<RewardLog> RewardLogList { get; set; }

        /// <summary>
        /// 最后一次操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    public class RewardLog {

        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }

        /// <summary>
        /// 奖励名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 奖励是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrorMsg { get; set; }
    }
}
