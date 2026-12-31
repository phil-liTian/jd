using Mc.Mall.Enum;
using MongoDB.Bson;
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
    /// 商户优惠表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopPromotion : IEntity<string>
    {
        /// <summary>
        /// 商户优惠ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 优惠ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 业务有效期开始时间（已废弃，请不要使用）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Obsolete]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 业务有效期结束时间（已废弃，请不要使用）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [Obsolete]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 状态（已废弃，请不要使用）
        /// </summary>
        [Obsolete]
        public Status Status { get; set; }

        public ShopPromotion()
        {
            Status = Status.Normal;
        }
    }
}
