using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Tuan.Entity.Tuan
{
    /// <summary>
    /// 卡券过期记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponExpired:IEntity<String>
    {
        /// <summary>
        /// 主键 orderItemdId_couponId
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderItemId { get; set; }
        /// <summary>
        /// 卡券ID
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 卡券过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpiredTime { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public CouponExpired()
        {
            CreateTime = DateTime.Now;
        }
    }
}
