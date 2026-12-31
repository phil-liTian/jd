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
    /// 活动过期退款任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityExpiredRrefundTask : IAutoIncr<long>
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
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 自动过期退款时间
        /// </summary>
        public DateTime AutoExpiredTime { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; } = 0;
        /// <summary>
        /// 任务状态
        /// </summary>
        public PromotionTaskStatus Status { get; set; }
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
        /// 构造
        /// </summary>
        public ActivityExpiredRrefundTask()
        {
            ShopID = 0;
            CreateTime = DateTime.Now;
        }
    }
}
