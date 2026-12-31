using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberQuest
{
    /// <summary>
    /// 会员任务奖励列表
    /// </summary>
    public class MemberQuestRewardListResponse : PageResponseModelV2<MemberQuestRewardListItemModel>
    {

    }
    /// <summary>
    /// 会员任务奖励信息
    /// </summary>
    public class MemberQuestRewardListItemModel
    {
        /// <summary>
        /// 奖励ID
        /// </summary>
        public long RewardId { get; set; }
        /// <summary>
        /// 自动化营销规则编号
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        ///任务名称
        /// </summary>
        public string QuestName { get; set; }
        ///// <summary>
        ///// 权重
        ///// </summary>
        //public int Rank { get; set; }
        /// <summary>
        /// 任务奖励
        /// </summary>
        public string QuestPrize { get; set; }
        /// <summary>
        /// 任务类型 1:永久，2:周期，3:限时
        /// </summary>
        public Enum.MemberQuest.MemberQuestType QuestType { get; set; }
        /// <summary>
        /// 任务达成类型 1:按次数，2:按金额
        /// </summary>
        public Enum.MemberQuest.MemberQuestClearType QuestClearType { get; set; }
        ///// <summary>
        ///// 已消费金额
        ///// </summary>
        //public decimal Amount { get; set; }
        ///// <summary>
        ///// 任务达成条件-消费金额
        ///// </summary>
        //public decimal QuestAmount { get; set; }
        ///// <summary>
        ///// 已消费次数
        ///// </summary>
        //public int ConsumeNum { get; set; }
        ///// <summary>
        ///// 任务达成条件-消费次数
        ///// </summary>
        //public int QuestConsumeNum { get; set; }
        ///// <summary>
        ///// 当前IMS触发次数
        ///// </summary>
        //public int IMSActiveNum { get; set; }
        ///// <summary>
        ///// 任务达成条件-IMS触发次数
        ///// </summary>
        //public int QuestIMSActiveNum { get; set; }
        ///// <summary>
        ///// 是否限制完成次数
        ///// </summary>
        //public bool IsLimitClear { get; set; }
        ///// <summary>
        ///// 可完成次数
        ///// </summary>
        //public int ClearCount { get; set; }
        ///// <summary>
        ///// 周期任务类型 1:每日，2:每周，3:每月，4:每年
        ///// </summary>
        //public Enum.MemberQuest.MemberQuestCycleType CycleType { get; set; }
        ///// <summary>
        ///// 每周期可完成次数
        ///// </summary>
        //public int CycleClearCount { get; set; }
        ///// <summary>
        ///// 限时任务开始时间
        ///// </summary>
        //public DateTime? StartTime { get; set; }
        ///// <summary>
        ///// 限时任务结束时间
        ///// </summary>
        //public DateTime? EndTime { get; set; }

        ///// <summary>
        ///// 用户完成次数
        ///// </summary>
        //public long UserClearCount { get; set; }
        
        ///// <summary>
        ///// 可领取奖励数
        ///// </summary>
        //public long RewardNum { get; set; }
        ///// <summary>
        ///// 可领取奖励ID集合
        ///// </summary>
        //public List<long> RewardIds { get; set; }
        /// <summary>
        /// 可选奖励内容
        /// </summary>
        public List<MemberQuestClearRewardModel> RewardInfos { get; set; }
        /// <summary>
        /// 是否有奖励可选
        /// </summary>
        public bool IsRewardInStock { get; set; }
        ///// <summary>
        ///// 是否完成
        ///// </summary>
        //public int IsClear { get; set; }
        /// <summary>
        /// 是否为用户选择奖励
        /// </summary>
        public bool IsUserSelectReward { get; set; }
        ///// <summary>
        ///// 最后完成时间
        ///// </summary>
        //public DateTime? LastClearTime { get; set; }
        /// <summary>
        /// 是否已奖励
        /// </summary>
        public bool IsRewarded { get; set; }
        /// <summary>
        /// 截止领取时间
        /// </summary>
        public DateTime? FinalReceiveTime { get; set; }
        /// <summary>
        /// 是否过期
        /// </summary>
        public bool IsExpired { get; set; }
        /// <summary>
        /// 奖励领取时间
        /// </summary>
        public DateTime? RewardTime { get; set; }
        /// <summary>
        /// 任务完成时间
        /// </summary>
        public DateTime? ClearTime { get; set; }
    }
}
