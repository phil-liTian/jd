using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Coupon
{
    [BsonIgnoreExtraElements]
    public class DiscountCouponReceiveRecord : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PICMID { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 用Id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 创建时间 领取时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
