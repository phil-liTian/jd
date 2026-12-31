using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Entity.Error
{
    [BsonIgnoreExtraElements]
    public class ErrorLog : IEntity<string>
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        public ErrorLogType LogType { get; set; }
        public string BusinessType { get; set; }
        public string ErrorFunc { get; set; }
        public string ErrorCode { get; set; }
        public string ErrMessage { get; set; }
        public string Exception { get; set; }
        public string Params { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LogTime { get; set; }
        public ErrorLog()
        {
            LogTime = DateTime.Now;
        }
    }
}