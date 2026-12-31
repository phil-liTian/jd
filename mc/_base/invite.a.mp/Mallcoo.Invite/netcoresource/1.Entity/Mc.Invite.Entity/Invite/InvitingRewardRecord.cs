using Mc.Invite.Enum;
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
    public class InvitingRewardRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long ActivityID { get; set; }
        public string InviteNo { get; set; }

        /// <summary>
        /// 是否是被邀请人奖励记录
        /// </summary>
        public bool IsBeInviteRecord { get; set; }


        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType Type { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// ItemID
        /// </summary>
        public long ItemID { get; set; }
        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpiredTime { get; set; }

        /// <summary>
        /// 发放奖励时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RewardTime { get; set; }

        /// <summary>
        /// 游戏机会地址
        /// </summary>
        public string Url { get; set; }
    }
}
