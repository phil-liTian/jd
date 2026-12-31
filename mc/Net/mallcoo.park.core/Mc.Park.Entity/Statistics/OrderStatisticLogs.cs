
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 订单统计日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderStatisticLogs : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 分类
        /// </summary>
        public int Category { get; set; }

        /// <summary>
        /// 时间 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 时间 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int ParkOrderStatus { get; set; }

        /// <summary>
        /// 计数
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 时间 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 消耗XX秒
        /// </summary>
        public long ElapsedMilliseconds { get; set; }
        /// <summary>
        /// 消耗XX秒
        /// </summary>
        /// </summary>
        public long ElapsedMilliseconds1 { get; set; }
        /// <summary>
        /// 错误
        /// </summary>
        public string Exception { get; set; }

    }
}
