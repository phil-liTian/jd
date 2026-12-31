using Mc.Custom.Enum;
using Mc.Custom.Enum.Community;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 奖励记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CommunityRewardRecord : LBaseMPEntity
    {
        /// <summary>
        /// 记录流水号
        /// </summary>
        public string RecordNo { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 记录触发奖励项的主表ID
        /// </summary>
        public string BusinessID { get; set; }
        /// <summary>
        /// 二级关联ID 
        /// </summary>
        public string SubBusinessID { get; set; }
        /// <summary>
        ///业务类型
        /// </summary>
        public RewardBusinessType BusinessType { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType? RewardType { get; set; }
        /// <summary>
        /// 奖励积分数
        /// </summary>
        public long RewardBonus { get; set; } = 0;
        /// <summary>
        /// 发放奖励时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RewardTime { get; set; }
        /// <summary>
        /// 奖励状态
        /// </summary>
        public RewardStatus RewardStatus { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 发送奖励
        /// </summary>
        public RewardedGame RewardedGame { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public RewardedCoupon RewardedCoupon { get; set; }
    }
    /// <summary>
    /// 奖励游戏
    /// </summary>
    public class RewardedGame 
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }

        /// <summary>
        /// 类型id
        /// </summary>
        public int TypeId { get; set; }
    }
    /// <summary>
    /// 奖励券
    /// </summary>
    public class RewardedCoupon {
        /// <summary>
        /// 规则ID
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 券
        /// </summary>
        public List<Coupon> CouponList { get; set; }

    }
    /// <summary>
    /// 券详情
    /// </summary>
    public class Coupon
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
    }
}
