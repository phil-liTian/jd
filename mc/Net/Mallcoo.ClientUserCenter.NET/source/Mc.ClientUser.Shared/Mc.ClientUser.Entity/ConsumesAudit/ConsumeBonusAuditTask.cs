using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 消费积分审计任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeBonusAuditTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 任务名称
        /// </summary>
        public string TaskName { get; set; }
        /// <summary>
        /// 审计目标百分比
        /// </summary>
        public double AuditTargetPercentage { get; set; }
        /// <summary>
        /// 积分开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind =DateTimeKind.Local)]
        public DateTime BonusStartTime { get; set; }
        /// <summary>
        /// 积分结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BonusEndTime { get; set; }
        /// <summary>
        /// 消费开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ConsumeStartTime { get; set; }
        /// <summary>
        /// 消费结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ConsumeEndTime { get; set; }
        /// <summary>
        /// 最小金额
        /// </summary>
        public double? MinAmount { get; set; }
        /// <summary>
        /// 最大金额
        /// </summary>
        public double? MaxAmount { get; set; }
        /// <summary>
        /// 最小积分
        /// </summary>
        public double? MinBonus { get; set; }
        /// <summary>
        /// 最大积分
        /// </summary>
        public double? MaxBonus { get; set; }
        /// <summary>
        /// 积分渠道集合
        /// </summary>
        public List<ClientUser.Enum.ConsBonusOrigin> ConsBonusOriginList { get; set; }
        /// <summary>
        /// 商户集合
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 消费积分总数
        /// </summary>
        public long ConsBonusCount { get; set; }
        /// <summary>
        /// 消费积分审计总数
        /// </summary>
        public long AuditCount { get; set; }
        /// <summary>
        /// 消费积分已审计总数
        /// </summary>
        public long AuditedCount { get; set; }
        /// <summary>
        /// 任务完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind =DateTimeKind.Local)]
        public DateTime? TaskCompleteTime { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public Enum.ConsumeBonusAuditTaskStatus TaskStatus { get; set; }
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public ConsumeBonusAuditTask()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            TaskStatus = Enum.ConsumeBonusAuditTaskStatus.Processing;
        }
    }
}
