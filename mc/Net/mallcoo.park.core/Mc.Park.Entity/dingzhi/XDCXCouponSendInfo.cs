using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 享道出行  新老权益 发放记录表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XDCXCouponSendInfo : IEntity<string>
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
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户类型 1：新；2：老；
        /// </summary>
        public int UserType { get; set; }

        /// <summary>
        /// 权益内容
        /// </summary>
        public string RightInfo { get; set; }

        /// <summary>
        /// 权益明细备注
        /// </summary>
        public string Memo { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
