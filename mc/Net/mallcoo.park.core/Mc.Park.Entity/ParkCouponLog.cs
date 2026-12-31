using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 券使用记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkCouponLog : IEntity<string>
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
        /// 停车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        ///  OpenId
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 券Code
        /// </summary>
        public string CouponCode { get; set; }

        /// <summary>
        /// 券抵扣金额（分）
        /// </summary>
        public double CouponFreeAmount { get; set; }

        /// <summary>
        /// 券抵扣时长（分钟）
        /// </summary>
        public double CouponFreeMinutes { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public ParkCouponLog()
        {

        }

        public ParkCouponLog(long mallID, long parkId, long uid, string openId, string couponCode, double couponFreeAmount = 0, double couponFreeMinutes = 0)
        {
            MallID = mallID;
            ParkID = parkId;
            UID = uid;
            OpenId = openId;
            CouponCode = couponCode;
            CouponFreeAmount = couponFreeAmount;
            CouponFreeMinutes = couponFreeMinutes;
            CreateTime = DateTime.Now;
        }
        public ParkCouponLog(long mallID, long parkId, long uid, string openId, string couponCode, string plateNo)
        {
            MallID = mallID;
            ParkID = parkId;
            UID = uid;
            OpenId = openId;
            CouponCode = couponCode;
            PlateNo = plateNo;
            CreateTime = DateTime.Now;
        }
    }
}
