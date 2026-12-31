using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MemberQuest.ContractModel
{
    [Serializable]
    public class MemberQuestConfigAddRequest
    {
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
        public bool IsRestrictCardTypeID { get; set; }
        /// <summary>
        /// 符合的会员等级ID
        /// </summary>
        public List<long> MallCardTypes { get; set; }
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
        public string CouponRuleListStr { get; set; }

        /// <summary>
        /// 是否奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }
        public string RewardGameListStr { get; set; }
        #endregion
        /// <summary>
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
        /// 任务达成条件-IMS触发次数
        /// </summary>
        public int IMSActiveNum { get; set; }
        /// <summary>
        /// 任务达成条件-消费次数
        /// </summary>
        public int ConsumeNum { get; set; }
        /// <summary>
        /// 任务达成条件-消费金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 是否能重复完成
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
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 限时任务结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        public MemberQuestConfig GetConfig()
        {
            if (QuestClearType == Enum.MemberQuest.MemberQuestClearType.IMSActiveNum)
            {
                if (IMSActiveNum == 0)
                {
                    IMSActiveNum = 1;
                }
            }
            return new MemberQuestConfig()
            {
                //Config赋值
                MallID = MallID,
                QuestName = QuestName,
                RuleID = RuleID,
                Rank = Rank,
                Desc = Desc,
                Info = Info,
                QuestPrize = QuestPrize,
                QuestType = QuestType,
                QuestClearType = QuestClearType,
                Amount = Amount,
                ConsumeNum = ConsumeNum,
                IMSActiveNum = IMSActiveNum,
                IsLimitClear = IsLimitClear,
                ClearCount = ClearCount,
                CycleType = CycleType,
                CycleClearCount = CycleClearCount,
                ClearUrl = ClearUrl,
                Status = Status,
                StartTime = StartTime,
                EndTime = EndTime.HasValue ? EndTime.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : EndTime,
                IsUserSelectReward = IsUserSelectReward,
                IsRewardBonus = IsRewardBonus,
                RewardBonus = RewardBonus,
                IsRewardCoupon = IsRewardCoupon,
                CouponRuleList = CouponRuleList,
                IsRewardGame = IsRewardGame,
                RewardGameList = RewardGameList,
                MallCardTypeIDs = MallCardTypes,
                IsRestrictMallCardTypeID = MallCardTypes != null && MallCardTypes.Count > 0
            };
        }
    }
}
