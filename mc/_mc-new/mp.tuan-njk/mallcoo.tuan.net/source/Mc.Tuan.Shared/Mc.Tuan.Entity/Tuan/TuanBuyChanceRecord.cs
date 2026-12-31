using Mc.Tuan.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购购买机会记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TuanBuyChanceRecord : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 营销活动ID
        /// </summary>
        public long ActivityId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 总购买机会
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public TuanBuyChanceRecord()
        {
            CreateTime = DateTime.Now;
        }
    }
}
