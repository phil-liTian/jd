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
    /// 活动优惠券适用商户更新任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityCouponTask : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 类型【1、活动；2、优惠】
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 活动优惠ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int TryCount { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public PromotionTaskStatus Status { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public ActivityCouponTask()
        {
            Type = 1;
            TryCount = 3;
            Status = PromotionTaskStatus.Queue;
            CreateTime = DateTime.Now;
        }
    }
}
