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
    public class TuanBuyChanceOrder : IEntity<string>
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
        /// 业务订单号，用于判重，同一笔交易只能增加一次机会
        /// </summary>
        public string BusinessOrderId { get; set; }

        /// <summary>
        /// 业务类型，暂时只有IMS,京东白得
        /// </summary>
        public BuyChanceBusinessType BusinessType { get; set; }

        /// <summary>
        /// 本次增加购买机会
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 业务号，用于业务方区别触发条件(例如:IMS营销计划ID)
        /// </summary>
        public string BusinessCode { get; set; }
        /// <summary>
        /// 本批次剩余机会
        /// </summary>
        public int? RemainCount { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
