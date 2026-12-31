using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository.IEntity;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;

namespace Mc.Custom.Entity.MemberQuest
{
    [BsonIgnoreExtraElements]
    public class MemberQuestConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 自动化营销规则编号
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        ///任务名称
        /// </summary>
        public string QuestName { get; set; }
        /// <summary>
        /// 任务描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 任务描述 - 富文本
        /// </summary>
        public string Info { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 任务奖励
        /// </summary>
        public string QuestPrize { get; set; }

        #region 任务限定会员等级
        /// <summary>
        /// 是否限制会员等级
        /// </summary>
        public bool IsRestrictMallCardTypeID { get; set; }
        /// <summary>
        /// 符合的会员等级
        /// </summary>
        public List<long> MallCardTypeIDs { get; set; }
        #endregion

        /// <summary>
        /// 是否为用户选择奖励
        /// </summary>
        public bool IsUserSelectReward { get; set; }
        #region 可选奖励内容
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
        /// 是否奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }
        #endregion
        /// <summary>
        /// 任务完成页面
        /// </summary>
        public string ClearUrl { get; set; }
        /// <summary>
        /// 任务类型 1:永久，2:周期，3:限时
        /// </summary>
        public Enum.MemberQuest.MemberQuestType QuestType { get; set; }
        /// <summary>
        /// 任务达成类型 0:按IMS触发次数，1:按消费笔数，2:按消费金额
        /// </summary>
        public Enum.MemberQuest.MemberQuestClearType QuestClearType { get; set; }
        /// <summary>
        /// 任务达成条件-消费金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 任务达成条件-消费笔数
        /// </summary>
        public int ConsumeNum { get; set; }
        /// <summary>
        /// 任务达成条件-IMS触发次数
        /// </summary>
        public int IMSActiveNum { get; set; }
        /// <summary>
        /// 是否限制完成次数
        /// </summary>
        public bool IsLimitClear { get; set; }
        /// <summary>
        /// 可完成次数
        /// </summary>
        public int ClearCount { get; set; }
        /// <summary>
        /// 周期任务类型 1:每日，2:每周，3:每月，4:每年
        /// </summary>
        public Enum.MemberQuest.MemberQuestCycleType CycleType { get; set; }
        /// <summary>
        /// 每周期可完成次数
        /// </summary>
        public int CycleClearCount { get; set; }
        /// <summary>
        /// 限时任务开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 限时任务结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 是否展示
        /// </summary>
        public bool IsShow { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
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
    }
}
