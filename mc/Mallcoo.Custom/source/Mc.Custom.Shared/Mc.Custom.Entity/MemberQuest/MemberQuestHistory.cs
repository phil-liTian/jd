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
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberQuestHistory : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 任务配置ID
        /// </summary>
        public long QuestID { get; set; }
        /// <summary>
        /// 任务名称
        /// </summary>
        public string QuestName { get; set; }
        /// <summary>
        /// 任务类型
        /// </summary>
        public Mc.Custom.Enum.MemberQuest.MemberQuestType QuestType { get; set; }
        /// <summary>
        /// 任务达成类型 1:按次数，2:按金额
        /// </summary>
        public Enum.MemberQuest.MemberQuestClearType QuestClearType { get; set; }
        /// <summary>
        /// 已消费金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 当前任务累计消费金额
        /// </summary>
        public decimal AmountTotal { get; set; }
        /// <summary>
        /// 已消费次数
        /// </summary>
        public int ConsumeNum { get; set; }
        /// <summary>
        /// 当前任务累计消费次数
        /// </summary>
        public int ConsumeNumTotal { get; set; }
        /// <summary>
        /// 当前IMS触达次数
        /// </summary>
        public int IMSActiveNum { get; set; }
        /// <summary>
        /// 当前任务IMS触达累计次数
        /// </summary>
        public int IMSActiveNumTotal { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 营销规则编号
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 奖励明细
        /// </summary>
        public string RewardDesc { get; set; }
        /// <summary>
        /// 用户
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 完成次数
        /// </summary>
        public int ClearCount { get; set; }
        /// <summary>
        /// 当前周期完成次数
        /// </summary>
        public int CycleClearCount { get; set; }
        /// <summary>
        /// 首次完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstClearTime { get; set; }
        /// <summary>
        /// 最后完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastClearTime { get; set; }
        /// <summary>
        /// 最后消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastConsumeTime { get; set; }
        /// <summary>
        /// 最后触发时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastIMSActiveTime { get; set; }
    }
}
