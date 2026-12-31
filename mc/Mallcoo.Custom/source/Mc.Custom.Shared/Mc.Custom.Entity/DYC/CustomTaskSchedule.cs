using Mc.CouponCenter.Enum;
using Mc.Custom.Enum.DYC;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.DYC
{
    /// <summary>
    /// 任务完成情况表
    /// </summary>
    public class CustomTaskSchedule: LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 活动id
        /// </summary>
        [SubDisplayName("活动ID", 1)]
        public long ActivityId { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        [SubDisplayName("活动名称", 2)]
        public string ActivityName { get; set; }
        /// <summary>
        /// IMS规则id
        /// </summary>
        [SubDisplayName("IMS规则id", 2.0001)]
        public string RuleId { get; set; }
        /// <summary>
        /// 子任务id
        /// </summary>
        public string SubtaskId { get; set; }
        /// <summary>
        /// 子任务名称
        /// </summary>
        [SubDisplayName("子任务名称", 3)]
        public string SubTaskName { get; set; }
        /// <summary>
        /// 子任务完成状态
        /// </summary>
        public Enum.DYC.TaskStatus subTaskStatus { get; set; }
        /// <summary>
        /// 活动完成状态
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("子任务完成状态", 10)]
        public string txtsubTaskStatus
        {
            get
            {
                return subTaskStatus.Description();
            }
        }
        /// <summary>
        /// 子任务开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Begin { get; set; }
        /// <summary>
        /// 子任务开始时间
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("子任务开始时间", 8)]
        public string txtBegin
        {
            get
            {
                return Begin.HasValue ? Begin.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            }
        }
        /// <summary>
        /// 子任务完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? End { get; set; }
        /// <summary>
        /// 子任务开始时间
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("子任务完成时间", 9)]
        public string txtEnd
        {
            get
            {
                return End.HasValue ? End.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            }
        }
        /// <summary>
        /// 子任务类型
        /// </summary>
        public TaskType Type { get; set; }

        [BsonIgnore]
        [SubDisplayName("子任务类型", 4)]
        public string txtType
        {
            get
            {
                return Type.Description();
            }
        }

        [BsonIgnore]
        [SubDisplayName("会员卡号", 6)]
        public string txtCardNo
        {
            get
            {
                return CardNo;
            }
        }
        [BsonIgnore]
        [SubDisplayName("手机号", 7)]
        public string txtMobile
        {
            get
            {
                return Mobile;
            }
        }

        /// <summary>
        /// 1：金额
        /// 2：笔数
        /// </summary>
        public int AmountOrNumber { get; set; }
        [BsonIgnore]
        [SubDisplayName("子任务目标类型", 5)]
        public string txtAmountOrNumber
        {
            get
            {
                if (AmountOrNumber == 1)
                {
                    return "金额";
                }
                else
                {
                    return "笔数";
                }
            }
        }
        /// <summary>
        /// 目标金额
        /// </summary>
        public decimal TargetAmount { get; set; }
        /// <summary>
        /// 完成金额
        /// </summary>
        public decimal CompleteAmount { get; set; }
        /// <summary>
        /// 目标笔数
        /// </summary>
        public int TargetNumber { get; set; }
        /// <summary>
        /// 完成笔数
        /// </summary>
        public int CompleteNumber { get; set; }
        /// <summary>
        /// 完成进度
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("完成进度", 11)]
        public string txtSpeedOfProgress
        {
            get
            {
                if(Type== TaskType.ProgressBar)
                {
                    if (AmountOrNumber == 1)
                    {
                        if (CompleteAmount > TargetAmount)
                        {
                            return "100%";
                        }
                        return $"{decimal.Round(CompleteAmount / TargetAmount * 100, 2, MidpointRounding.AwayFromZero)}%";
                    }
                    else
                    {
                        if (CompleteNumber >= TargetNumber)
                        {
                            return $"{TargetNumber}/{TargetNumber}";
                        }
                        return $"{CompleteNumber}/{TargetNumber}";
                    }
                }
                return "";
            }
        }
        public bool IsComplete()
        {
            if (Type == TaskType.ProgressBar)
            {
                if (AmountOrNumber == 1)
                {
                    if(CompleteAmount>= TargetAmount)
                    {
                        subTaskStatus = Enum.DYC.TaskStatus.Completed;
                        return true;
                    }
                }
                else
                {
                    if(CompleteNumber>= TargetNumber)
                    {
                        subTaskStatus = Enum.DYC.TaskStatus.Completed;
                        return true;
                    }
                }
            }
            else
            {
                subTaskStatus = Enum.DYC.TaskStatus.Completed;
                return true;
            }
            return false;
        }
    }
}
