using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MemberQuest.ContractModel
{
    public class MemberQuestConfigEditRequest
    {
        /// <summary>
        /// 主键
        /// </summary>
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
        /// 权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 任务奖励
        /// </summary>
        public string QuestPrize { get; set; }
        /// <summary>
        /// 任务完成页面
        /// </summary>
        public string ClearUrl { get; set; }
        /// <summary>
        /// 任务类型 1:永久，2:周期，3:限时
        /// </summary>
        public Enum.MemberQuest.MemberQuestType QuestType { get; set; }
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
            return new MemberQuestConfig()
            {
                //Config赋值
                ID = ID,
                MallID = MallID,
                QuestName = QuestName,
                RuleID = RuleID,
                Rank = Rank,
                Desc = Desc,
                QuestPrize = QuestPrize,
                QuestType = QuestType,
                IsLimitClear = IsLimitClear,
                ClearCount = ClearCount,
                CycleType = CycleType,
                CycleClearCount = CycleClearCount,
                ClearUrl = ClearUrl,
                Status = Status,
                StartTime = StartTime,
                EndTime = EndTime.HasValue ? EndTime.Value.AddHours(23).AddMinutes(59).AddSeconds(59) : EndTime
            };
        }
    }
}
