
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
    /// 订单数统计-按小时
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderStatisticHours : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 时间 yyyy-MM-dd HH
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int ParkOrderStatus { get; set; }

        /// <summary>
        /// 计数
        /// </summary>
        public long Count { get; set; }
    }
}

