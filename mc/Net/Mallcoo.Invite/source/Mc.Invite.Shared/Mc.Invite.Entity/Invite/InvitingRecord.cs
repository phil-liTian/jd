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
    /// 邀请记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InvitingRecord : IAutoIncr<long>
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
        /// 邀请记录类型，邀新还是邀付费
        /// </summary>
        public InviteRecordType InviteType { get; set; } = InviteRecordType.OpenCard;

        /// <summary>
        /// 邀请编号
        /// </summary>
        public string InviteNo { get; set; }

        /// <summary>
        /// 邀请活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }

        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string ActivityName { get; set; }

        #region 企微配置20230606
        /// <summary>
        ///二维码Id
        /// </summary>
        public long? QrCodeId { get; set; }

        /// <summary>
        ///企微二维码配置Id
        /// </summary>
        public long? ActivityBusinessConfigId { get; set; }
        /// <summary>
        /// 业务编码
        /// </summary>
        public int? ActivityBusinessCode { get; set; }
        #endregion


        /// <summary>
        /// 邀请成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InviteTime { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InviteUID { get; set; }

        /// <summary>
        /// 邀请人手机号
        /// </summary>
        public string InviteMobile { get; set; }

        /// <summary>
        /// 邀请人姓名
        /// </summary>
        public string InviteName { get; set; }

        /// <summary>
        /// 邀请人卡号
        /// </summary>
        public string InviteCardNo { get; set; }

        /// <summary>
        /// 被邀请人ID
        /// </summary>
        public long BeInviteUID { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        public string BeInviteMobile { get; set; }

        /// <summary>
        /// 被邀请人姓名
        /// </summary>
        public string BeInviteName { get; set; }

        /// <summary>
        /// 被邀请人卡号
        /// </summary>
        public string BeInviteCardNo { get; set; }

        /// <summary>
        /// 奖励状态
        /// </summary>
        public RewardStatus RewardStatus { get; set; }

        /// <summary>
        /// 被邀请人奖励状态
        /// </summary>
        public RewardStatus BeRewardStatus { get; set; }

        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }

        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<RewardedCoupon> RewardCouponList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 奖励游戏
        /// </summary>
        public List<RewardedGame> RewardGameList { get; set; }
        /// <summary>
        /// 团购奖励
        /// </summary>
        public bool IsRewardTuan { get; set; }
        /// <summary>
        /// 是否有团购奖励
        /// </summary>
        public List<RewardedTuan> RewardTuanList { get; set; }
        /// <summary>
        /// 是否有满赠奖励
        /// </summary>
        public bool IsRewardManZeng { get; set; }
        /// <summary>
        /// 满赠奖励
        /// </summary>
        public List<RewardedManZeng> RewardManZengList { get; set; }


        #region 被邀请人奖励
        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonusFriends { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonusFriends { get; set; }

        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCouponFriends { get; set; }
        /// <summary>
        /// 是否团购奖励
        /// </summary>
        public bool IsRewardTuanFriends { get; set; }
        /// <summary>
        /// 是否团购奖励
        /// </summary>
        public bool IsRewardManZengFriends { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<RewardedCoupon> RewardCouponListFriends { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGameFriends { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardedGame> RewardGameListFriends { get; set; }
        /// <summary>
        /// 团购奖励
        /// </summary>
        public List<RewardedTuan> RewardTuanListFriends { get; set; }
        /// <summary>
        /// 满赠奖励
        /// </summary>
        public List<RewardedManZeng> RewardManZengListFriends { get; set; }

        #endregion

        /// <summary>
        /// 阶梯邀请奖励规则编号
        /// </summary>
        public string InviteRewardRuleNo { get; set; }

        /// <summary>
        /// 奖励日志ID
        /// </summary>
        public string InvitingRewardLogID { get; set; }
        #region  2020年12月4日   武商邀新增加邀请中的字段
        /// <summary>
        /// 邀新记录状态
        /// </summary>
        public Enum.invite.InvitingRecordStatus RecordStatus { get; set; } = Enum.invite.InvitingRecordStatus.InviteSuccess;
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
        #endregion
    }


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
    }

    public class RewardedCoupon
    {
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
    public class RewardedTuan
    {
        /// <summary>
        /// 营销活动id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 活动标签
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 活动商品数
        /// </summary>
        public string GoodsNumber { get; set; }
        public int Count { get; set; }
    }
    public class RewardedManZeng
    {
        /// <summary>
        /// 满赠活动id
        /// </summary>
        public int IBRID { get; set; }
        /// <summary>
        /// 满赠活动名称
        /// </summary>
        public string IBRName { get; set; }
        public int Count { get; set; }
    }
}
