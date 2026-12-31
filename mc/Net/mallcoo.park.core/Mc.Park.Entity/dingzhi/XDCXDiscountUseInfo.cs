
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    ///  定制优惠(享道出行)（每个注册用户可享受一次）
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XDCXDiscountUseInfo : IEntity<string>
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 抵扣金额（分）
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 状态（1|未使用，0|已使用）
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public XDCXDiscountUseInfo()
        {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
            Amount = 500;
            ExpireTime = DateTime.Now.AddDays(13).Date;//14天有效，包含当天
        }
        //public DZDiscountUseInfo(long mallID, long parkId, long oid, long uid, string mobile, string plateNo, int type, string identity, int minutes = 0, int amount = 0, string rightName = "")
        //{
        //    MallID = mallID;
        //    ParkID = parkId;
        //    OrderID = oid;
        //    UID = uid;
        //    Mobile = mobile;
        //    PlateNo = plateNo;
        //    Type = type;
        //    Identify = identity;
        //    Minutes = minutes;
        //    Amount = amount;
        //    RightsName = rightName;
        //    CreateTime = DateTime.Now;
        //}
    }
}
