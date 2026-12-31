using Mc.Custom.Enum.DYC;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using System.ComponentModel;

namespace Mc.Custom.Entity.DYC
{
    /// <summary>
    /// 朝阳大悦城
    /// 自定义任务活动
    /// </summary>
    public class CustomTaskActivity : LBaseMPEntity
    {
        /// <summary>
        /// 是否初始化数据完成
        /// </summary>
        public bool InitCompleted { get; set; } = false;
        /// <summary>
        /// 活动编号
        /// </summary>
        public string ActivityNo { get; set; }
        /// <summary>
        /// 发布状态
        /// 【0：已禁用，1：已开启】
        /// </summary>
        public int PublishStatus { get; set; } = 0;
        [BsonIgnore]
        public string txtPublishStatus
        {
            get
            {
                switch (PublishStatus)
                {
                    case 0:
                        return "已禁用";
                    case 1:
                        return "已开启";
                }
                return "";
            }
        }

        /// <summary>
        /// 任务状态
        /// 【1：未开始，2：生效中，3：已结束】
        /// </summary>
        [BsonIgnore]
        public int ActivityStatus
        {
            get
            {
                if (ActivityBegin > DateTime.Now)
                {
                    return 1;
                }
                if (ActivityBegin <= DateTime.Now && DateTime.Now <= ActivityEnd)
                {
                    return 2;
                }
                if (ActivityEnd < DateTime.Now)
                {
                    return 3;
                }
                return 0;
            }
        }
        [BsonIgnore]
        public string txtActivityStatus
        {
            get
            {
                int temp = ActivityStatus;
                switch (temp)
                {
                    case 1:
                        return "未开始";
                    case 2:
                        return "生效中";
                    case 3:
                        return "已结束";
                }
                return "";
            }
        }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityBegin
        {
            get { return begin; }
            set
            {
                begin = value;
                if (ActivityEnd.HasValue)
                {
                    if (begin > ActivityEnd)
                    {
                        throw new Exception("开始时间不能大于结束时间");
                    }
                }
            }
        }
        private DateTime? begin;
        /// <summary>
        /// 活动结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ActivityEnd
        {
            get { return end; }
            set
            {
                end = value;
                if (ActivityBegin.HasValue)
                {
                    if (end < ActivityBegin)
                    {
                        throw new Exception("开始时间不能大于结束时间");
                    }
                }
            }
        }
        private DateTime? end;
        /// <summary>
        /// 活动头图
        /// </summary>
        public string ActivityImg { get; set; }
        /// <summary>
        /// 背景图地址
        /// </summary>
        public string ActivityBackground { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 主动【Active：1】
        /// 被动【Passive：2】
        /// </summary>
        public Access DistributionMethod { get; set; } = Access.Active;
        /// <summary>
        /// 可获得奖励的达成任务数
        /// </summary>
        public int ReachNum { get; set; }
        /// <summary>
        /// 全局奖励名额
        /// </summary>
        public int AwardQuota { get; set; }
        /// <summary>
        /// 已达成数
        /// </summary>
        public int ToAchieveNum { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; } = new List<PutInCoupon>();
        /// <summary>
        /// 是否有券奖励
        /// </summary>
        public bool HasCoupon { get; set; } = false;
        /// <summary>
        /// 奖励积分数额
        /// </summary>
        public int Points { get; set; } = 0;
        /// <summary>
        /// 是否有积分奖励
        /// </summary>
        public bool HasPoint { get; set; } = false;
        /// <summary>
        /// 抽奖机会
        /// </summary>
        public SubRewardGame Rewardgame { get; set; } = new SubRewardGame();
        /// <summary>
        /// 是否有抽奖机会奖励
        /// </summary>
        public bool HasRewardGame { get; set; } = false;
        /// <summary>
        /// 团购奖励
        /// </summary>
        public Tuan TuanReward { get; set; } = new Tuan();
        /// <summary>
        /// 是否有团购奖励
        /// </summary>
        public bool HasTuan { get; set; } = false;
        /// <summary>
        /// 子任务列表
        /// </summary>
        public List<SubTask> SubTasks
        {
            get
            {
                if (subtasks == null || subtasks.Count == 0)
                {
                    subtasks = new List<SubTask>()
                    {
                        new SubTask()
                        {
                            Name="",
                            RuleId="",
                            TaskExplain="",
                            TaskType=new SubTaskType(),
                            Tlink=new TaskLink()
                        }
                    };
                }
                return subtasks;
            }
            set { subtasks = value; }
        }
        private List<SubTask> subtasks;
        /// <summary>
        /// 奖励内容
        /// </summary>
        [BsonIgnore]
        public string RewardText
        {
            get
            {
                string result = string.Empty;
                if (HasCoupon)
                {
                    result += (string.IsNullOrEmpty(result) ? "" : ",") + "券";
                }
                if (HasPoint)
                {
                    result +=(string.IsNullOrEmpty(result)?"":",")+ "积分";
                }
                if (HasRewardGame)
                {
                    result += (string.IsNullOrEmpty(result) ? "" : ",") + "抽奖机会";
                }
                if (HasTuan)
                {
                    result += (string.IsNullOrEmpty(result) ? "" : ",") + "团购机会";
                }
                return result;
            }
        }
    }
    public class SubTask
    {
        /// <summary>
        /// 
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 子任务名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 任务跳转链接
        /// </summary>
        public TaskLink Tlink { get; set; }
        /// <summary>
        /// 子任务类型
        /// </summary>
        public SubTaskType TaskType { get; set; } = new SubTaskType();
        /// <summary>
        /// 规则id
        /// </summary>
        public string RuleId { get; set; }
        /// <summary>
        /// 任务说明
        /// </summary>
        public string TaskExplain { get; set; }


    }
    public class TaskLink
    {
        /// <summary>
        /// 跳转方式
        /// 0：无，1：系统功能。2：自定义链接，3：小程序跳转
        /// </summary>
        public int LintType { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
        /// <summary>
        /// 小程序ID
        /// </summary>
        public string WeAppAppId { get; set; }
        /// <summary>
        /// 小程序path
        /// </summary>
        public string WeAppPath { get; set; }
        /// <summary>
        /// 小程序extraData
        /// </summary>
        public string WeAppExtraData { get; set; }
    }
    public class SubTaskType
    {
        /// <summary>
        /// 子任务类型
        /// 【进度条，1】
        /// 【非进度条，2】
        /// </summary>
        public TaskType Type { get; set; } = TaskType.ProgressBar;

        #region 进度条
        /// <summary>
        /// 1：金额
        /// 2：笔数
        /// </summary>
        public int AmountOrNumber { get; set; } = 1;
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 笔数
        /// </summary>
        public int Number { get; set; }
        #endregion

        #region 非进度条
        /// <summary>
        /// 是否需要初始化数据
        /// </summary>
        public bool NeedInit { get; set; }
        /// <summary>
        /// 表API
        /// </summary>
        public string TabApi { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Begin { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? End { get; set; }
        #endregion
    }
    public class Tuan
    {
        /// <summary>
        /// 营销活动id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 团购机会次数
        /// </summary>
        public int RewardCount { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string Name { get; set; }
        [BsonIgnore]
        public string TuanName
        {
            get
            {
                return Name;
            }
        }
        /// <summary>
        /// 营销活动地址
        /// </summary>
        public string TuanUrl { get; set; }
    }
    public class SubRewardGame: RewardGame
    {
        /// <summary>
        /// 团购地址
        /// </summary>
        public string GameUrl { get; set; }
    }
}
