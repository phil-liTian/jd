using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.Activity
{
    /// <summary>
    /// 活动自动退款任务记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityExpiredRrefundRecord : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        // <summary>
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
        /// 任务执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 执行结果
        /// </summary>
        public PromotionTaskStatus ExecuteStatus { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityExpiredRrefundRecord()
        {
            ShopID = 0;
            CreateTime = DateTime.Now;
        }
    }
}
