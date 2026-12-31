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
    /// 我领取的优惠券
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Coupon : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商城ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        /// 优惠券ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 领取人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        ///优惠名称
        /// </summary>
        public string PromotionName { get; set; }
        
        /// <summary>
        ///时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
