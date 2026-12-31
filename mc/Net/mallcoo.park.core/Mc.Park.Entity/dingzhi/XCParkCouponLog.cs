
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 券使用记录 （新城，新天地，BFC外滩金融中心）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class XCParkCouponLog : IEntity<string>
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
        /// 券类型 1|叠加券，2|非叠加券
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 状态（1|未使用，0|已使用）
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public XCParkCouponLog()
        {
        }

        public XCParkCouponLog(long mallID, long parkId, long uid, string openId, string couponCode, double couponFreeAmount = 0, double couponFreeMinutes = 0,int type = 1)
        {
            MallID = mallID;
            ParkID = parkId;
            UID = uid;
            OpenId = openId;
            CouponCode = couponCode;
            CouponFreeAmount = couponFreeAmount;
            CouponFreeMinutes = couponFreeMinutes;
            CreateTime = DateTime.Now;
            CouponType = type;
            Status = Status.Freezed;
        }
    }
}
