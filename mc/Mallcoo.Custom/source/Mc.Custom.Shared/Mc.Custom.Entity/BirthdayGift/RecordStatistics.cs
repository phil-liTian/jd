using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BirthdayGift
{
    /// <summary>
    ///  领取记录统计
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RecordStatistics : IEntity<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 券分组ID
        /// </summary>
        public long CouponGroupID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 一个周期内首次兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstExchangeTime { get; set; }

        /// <summary>
        /// 一个周期内最后一次兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastExchangeTime { get; set; }

        /// <summary>
        /// 一个周期内兑换的数量
        /// </summary>
        public int Count { get; set; }
    }


}
