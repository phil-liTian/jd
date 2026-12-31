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
    /// 邀请活动
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class InvitingActivity : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 邀请活动名称
        /// </summary>
        public string Name { get; set; }

        #region 标准邀请新增字段
        /// <summary>
        /// 邀请活动 头图
        /// </summary>
        public string Photo { get; set; }


        /// <summary>
        /// 邀请活动类型 //增加邀新企微 类型
        /// </summary>
        public InviteActivityType ActivityType { get; set; }


        #region 企微配置20230606
        /// <summary>
        ///二维码Id
        /// </summary>
        public long? QrCodeId { get; set; }
        /// <summary>
        ///企微二维码配置Id
        /// </summary>
        public long? BusinessConfigId { get; set; }
        /// <summary>
        /// 业务编码
        /// </summary>
        public int? BusinessCode { get; set; }
        /// <summary>
        /// 企微邀新数量是否包含本身
        /// </summary>
        public bool? ItSelf { get; set; }
        #endregion

        #endregion

        /// <summary>
        /// 详情、活动详情
        /// </summary>
        public string InviteDetail { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 奖励规则
        /// </summary>
        public string RewardRule { get; set; }

        /// <summary>
        /// 奖励说明
        /// </summary>
        public string RewardNote { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        public ShareContent ShareContent { get; set; }

        #region 邀请阶梯奖励规则
        /// <summary>
        /// 邀请阶梯奖励规则
        /// </summary>
        public List<InviteRewardRuleModel> InviteRewardRuleList { get; set; }
        #endregion

        #region 邀请奖励规则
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
        [BsonIgnore]
        public string txtRewardContent
        {
            get
            {
                List<string> Rewards = new List<string>();
                if (InviteRewardRuleList != null)
                {
                    InviteRewardRuleList.ForEach(x =>
                    {
                        if (x.IsRewardBonus)
                        {
                            Rewards.Add("积分");
                        }
                        if (x.IsRewardCoupon)
                        {
                            Rewards.Add("券");
                        }
                        if (x.IsRewardGame)
                        {
                            Rewards.Add("抽奖");
                        }
                        if (x.IsRewardTuan)
                        {
                            Rewards.Add("团购");
                        }
                        if (x.IsRewardManZeng)
                        {
                            Rewards.Add("满赠");
                        }
                    });
                }
                else
                {
                    if (IsRewardBonus)
                    {
                        Rewards.Add("积分");
                    }
                    if (IsRewardCoupon)
                    {
                        Rewards.Add("券");
                    }
                    if (IsRewardGame)
                    {
                        Rewards.Add("抽奖");
                    }
                }
                return string.Join("+", Rewards.Distinct());
            }
        }
        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }

        /// <summary>
        /// 邀请次数
        /// </summary>
        public int InvitingCount { get; set; }

        /// <summary>
        /// 奖励上限
        /// </summary>
        public int RewardUpperLimit { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public InviteStatus Status { get; set; }

        #endregion

        #region 被邀请人奖励
        /// <summary>
        /// 被邀请人奖励-是否奖励积分
        /// </summary>
        public bool IsRewardBonusFriends { get; set; }

        /// <summary>
        /// 被邀请人奖励-奖励积分数
        /// </summary>
        public int RewardBonusFriends { get; set; }

        /// <summary>
        /// 被邀请人奖励-是否奖励券
        /// </summary>
        public bool IsRewardCouponFriends { get; set; }

        [BsonIgnore]
        public string txtRewardContentFriends
        {
            get
            {
                List<string> Rewards = new List<string>();
                    if (IsRewardBonusFriends)
                    {
                        Rewards.Add("积分");
                    }
                    if (IsRewardCouponFriends)
                    {
                        Rewards.Add("券");
                    }
                    if (IsRewardGameFriends)
                    {
                        Rewards.Add("抽奖");
                }
                if (IsRewardTuanFriends)
                {
                    Rewards.Add("团购");
                }
                if (IsRewardManZengFriends)
                {
                    Rewards.Add("满赠");
                }

                return string.Join("+", Rewards.Distinct());
            }
        }
        /// <summary>
        /// 被邀请人奖励-奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleListFriends { get; set; }

        /// <summary>
        /// 被邀请人奖励-奖励游戏机会
        /// </summary>
        public bool IsRewardGameFriends { get; set; }

        /// <summary>
        /// 被邀请人奖励-游戏
        /// </summary>
        public List<RewardGame> RewardGameListFriends { get; set; }

        /// <summary>
        /// 是否有团购机会
        /// </summary>
        public bool IsRewardTuanFriends { get; set; }

        /// <summary>
        /// 团购
        /// </summary>
        public List<Tuan> RewardTuanListFriends { get; set; }

        /// <summary>
        /// 是否有满赠机会
        /// </summary>
        public bool IsRewardManZengFriends { get; set; }

        /// <summary>
        /// 满赠
        /// </summary>
        public List<ManZeng> RewardManZengListFriends { get; set; }

        #endregion

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 转发内容
        /// </summary>
        public ShareContent UserShareContent { get; set; }


        /// <summary>
        /// 好友助力落地页配置
        /// </summary>
        public ShareContent FriendShareContent { get; set; }


    }

    public class RewardGame
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 类型id
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效期-开始
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EEndTime { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 游戏地址
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券编码
        /// </summary>
        public long RuleID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }
        /// <summary>
        /// 修改的投放量
        /// </summary>
        [BsonIgnore]
        public int? UpdatePutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }

        public int ThirdPartyItemID { get; set; }


    }

    public class Tuan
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
        /// 商场id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 活动规则
        /// </summary>
        public int Type { get; set; }
        public string txtType { get; set; }
        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 活动标签
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 活动商品数
        /// </summary>
        public string GoodsNumber { get; set; }
    }
    public class ManZeng
    {
        /// <summary>
        /// 启用时间
        /// </summary>
        public string txtEnableTime { get; set; }
        /// <summary>
        /// 显示时间
        /// </summary>
        public string txtShowTime { get; set; }
        /// <summary>
        /// 满赠活动id
        /// </summary>
        public int IBRID { get; set; }
        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 满赠活动名称
        /// </summary>
        public string IBRName { get; set; }
        /// <summary>
        /// 是否支持额外参与机会
        /// </summary>
        public string IsExtraChance { get; set; }
        /// <summary>
        /// 计算规则描述
        /// </summary>
        public string CalcuRuleDesc { get; set; }
        /// <summary>
        /// 计算方式描述
        /// </summary>
        public string CalcuWayDesc { get; set; }
        /// <summary>
        /// 启用时间【开始】
        /// </summary>
        public string EnableBeginTime { get; set; }
        /// <summary>
        /// 启用时间【结束】
        /// </summary>
        public string EnableEndTime { get; set; }
        /// <summary>
        /// 展示时间【开始】
        /// </summary>
        public string ShowBeginTime { get; set; }
        /// <summary>
        /// 展示时间【结束】
        /// </summary>
        public string ShowEndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int State { get; set; }
        /// <summary>
        /// 对应子规则集合
        /// </summary>
        public List<GetRuleAdvancedListItem> GetRuleAdvancedList { get; set; }


    }
    public class GetRuleAdvancedListItem
    {
        /// <summary>
        /// 满赠子规则ID
        /// </summary>
        public int IARID { get; set; }
        /// <summary>
        /// 满赠子规则名称
        /// </summary>
        public string IARName { get; set; }
    }

    public class ShareContent
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 海报
        /// </summary>
        public string Poster { get; set; }
    }

    /// <summary>
    /// 邀请阶段奖励规则
    /// </summary>
    public class InviteRewardRuleModel
    {
        /// <summary>
        /// 阶梯邀请奖励规则编号
        /// </summary>
        public string InviteRewardRuleNo { get; set; }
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
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }

        /// <summary>
        /// 是否有团购机会
        /// </summary>
        public bool IsRewardTuan { get; set; }

        /// <summary>
        /// 团购
        /// </summary>
        public List<Tuan> RewardTuanList { get; set; }

        /// <summary>
        /// 是否有满赠机会
        /// </summary>
        public bool IsRewardManZeng { get; set; }

        /// <summary>
        /// 满赠
        /// </summary>
        public List<ManZeng> RewardManZengList { get; set; }


        /// <summary>
        /// 邀请次数
        /// </summary>
        public int InvitingCount { get; set; }

        /// <summary>
        /// 奖励上限
        /// </summary>
        public int RewardUpperLimit { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public InviteStatus Status { get; set; }

    }

    /// <summary>
    /// 规则比较器
    /// </summary>
    public class InviteRewardRuleComparer : IEqualityComparer<InviteRewardRuleModel>
    {
        public bool Equals(InviteRewardRuleModel x, InviteRewardRuleModel y)
        {
            return x.InviteRewardRuleNo == y.InviteRewardRuleNo;
        }

        public int GetHashCode(InviteRewardRuleModel obj)
        {
            return 0;
        }
    }
    /// <summary>
    /// 券比较器
    /// </summary>
    public class PutInCouponComparer : IEqualityComparer<PutInCoupon>
    {
        public bool Equals(PutInCoupon x, PutInCoupon y)
        {
            return x.PutID == y.PutID;
        }

        public int GetHashCode(PutInCoupon obj)
        {
            return 0;
        }
    }
}