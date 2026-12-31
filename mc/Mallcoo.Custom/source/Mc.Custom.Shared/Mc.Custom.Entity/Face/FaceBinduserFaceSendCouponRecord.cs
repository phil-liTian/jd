using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Face
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FaceBinduserFaceSendCouponRecord : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long CouponPICMID { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        public bool IsSendCoupon { get; set; } = false;
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
    }
}
