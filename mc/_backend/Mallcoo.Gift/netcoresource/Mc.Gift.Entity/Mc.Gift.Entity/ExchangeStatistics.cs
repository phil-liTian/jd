using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.Gift.Enum;
using Mc.Mall.Enum;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 限购统计表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExchangeStatistics : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public long GiftID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 一个周期内首次兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstExchangeTime { get; set; }

        /// <summary>
        /// 一个周期内最后一次兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind =DateTimeKind.Local)]
        public DateTime LastExchangeTime { get; set; }

        /// <summary>
        /// 一个周期内兑换的数量
        /// </summary>
        public int Count { get; set; }
    }
}
