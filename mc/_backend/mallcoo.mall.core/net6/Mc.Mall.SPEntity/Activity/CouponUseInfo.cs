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
    /// 券使用记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CouponUseInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 券Code
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 无参构造
        /// </summary>
        public CouponUseInfo()
        {
            CreateTime = DateTime.Now;
        }
        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="activityID"></param>
        /// <param name="uid"></param>
        /// <param name="couponCode"></param>
        public CouponUseInfo(long mallID,long activityID,long uid, string couponCode)
        {
            MallID = mallID;
            UID = uid;
            CouponCode = couponCode;
            ActivityID = activityID;
            CreateTime = DateTime.Now;
        }
    }
}
