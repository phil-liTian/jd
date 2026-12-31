using Mc.CouponCenter.Enum;
using Mc.Custom.ClientApp.Service.ContractModel.CityMemberRight;
using Mc.Custom.Entity.DYC;
using Mc.Custom.Enum.DYC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CYDYC
{
    public class CustomTaskActivityConfigResponse
    {
        /// <summary>
        /// 活动编号
        /// </summary>
        public string ActivityNo { get; set; }
        ///// <summary>
        ///// 发布状态
        ///// 【0：已禁用，1：已开启】
        ///// </summary>
        //public int PublishStatus { get; set; } = 0;
        //[BsonIgnore]
        //public string txtPublishStatus
        //{
        //    get
        //    {
        //        switch (PublishStatus)
        //        {
        //            case 0:
        //                return "已禁用";
        //            case 1:
        //                return "已开启";
        //        }
        //        return "";
        //    }
        //}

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
        public DateTime? ActivityBegin{get;set;}
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public DateTime? ActivityEnd { get; set; }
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
        /// 当前用户已完成子任务数
        /// </summary>
        public int CompleteNum
        {
            get
            {
                return SubTasks.Count(x => x.subTaskStatus == Enum.DYC.TaskStatus.Completed);
            }
        }
        /// <summary>
        /// 全局奖励名额
        /// </summary>
        public int AwardQuota { get; set; }
        /// <summary>
        /// 已达成人数
        /// </summary>
        public int ToAchieveNum { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<Mc.Custom.Entity.PutInCoupon> CouponRuleList { get; set; } = new List<Mc.Custom.Entity.PutInCoupon>();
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
        public List<CompleteSubTask> SubTasks{get;set;}
        ///// <summary>
        ///// 奖励内容
        ///// </summary>
        //[BsonIgnore]
        //public string RewardText
        //{
        //    get
        //    {
        //        string result = string.Empty;
        //        if (HasCoupon)
        //        {
        //            result += (string.IsNullOrEmpty(result) ? "" : ",") + "券";
        //        }
        //        if (HasPoint)
        //        {
        //            result += (string.IsNullOrEmpty(result) ? "" : ",") + "积分";
        //        }
        //        if (HasRewardGame)
        //        {
        //            result += (string.IsNullOrEmpty(result) ? "" : ",") + "抽奖机会";
        //        }
        //        if (HasTuan)
        //        {
        //            result += (string.IsNullOrEmpty(result) ? "" : ",") + "团购机会";
        //        }
        //        return result;
        //    }
        //}
        /// <summary>
        /// 活动的完成情况
        /// </summary>
        public ActivityCompleted activityCompleted { get; set; }

    }

    public class CompleteSubTask: SubTask
    {
        /// <summary>
        /// 子任务完成状态
        /// </summary>
        public Enum.DYC.TaskStatus subTaskStatus { get; set; }
        public string txtsubTaskStatus
        {
            get
            {
                return subTaskStatus.Description();
            }
        }
        /// <summary>
        /// 完成金额
        /// </summary>
        public decimal? CompleteAmount { get; set; }
        /// <summary>
        /// 完成笔数
        /// </summary>
        public int? CompleteNumber { get; set; }
        /// <summary>
        /// 任务进度
        /// </summary>
        public string txtSpeedOfProgress
        {
            get
            {
                if(TaskType.Type== Enum.DYC.TaskType.ProgressBar)
                {
                    if (TaskType.AmountOrNumber == 1)
                    {
                        if (CompleteAmount.HasValue)
                        {
                            if(CompleteAmount.Value> TaskType.Amount)
                            {
                                return "100%";
                            }
                            return $"{decimal.Round(CompleteAmount.Value / TaskType.Amount * 100, 2, MidpointRounding.AwayFromZero)}%";
                        }
                        else
                        {
                            return $"0.00%";
                        }
                    }
                    else
                    {
                        if (CompleteNumber >= TaskType.Number)
                        {
                            return $"{TaskType.Number}/{TaskType.Number}";
                        }
                        return $"{CompleteNumber}/{TaskType.Number}";
                    }
                }
                else
                {
                    return "";
                }
            }
        }

    }
}
