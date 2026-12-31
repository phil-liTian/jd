using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 开票任务【获取开票结果】
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ActivityBillingTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 开票记录编号
        /// </summary>
        public long BillingRecordID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 发票中心订单号
        /// </summary>
        public string InvoiceOrderNo { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public PromotionTaskStatus Status { get; set; }
        /// <summary>
        /// 重试次数 执行一次增加1 默认0
        /// </summary>
        public int TryCount { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 任务待执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityBillingTask()
        {
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            TryCount = 0;
        }
    }
}
