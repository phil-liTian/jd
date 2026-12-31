using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 身份证认证记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IdCardRecord : BaseMallEntity
    {
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        public string IDNumber { get; set; }
        /// <summary>
        /// 认证时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RecordTime { get; set; }

        /// <summary>
        /// 身份认证信息详情
        /// </summary>
        public IdCardDetails IdCardDetails { get; set; }
    }

    /// <summary>
    /// 身份认证信息详情
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IdCardDetails
    {
        /// <summary>
        /// 地址
        /// </summary>
        public string addr { get; set; }
        /// <summary>
        /// 地区代码
        /// </summary>
        public string addrCode { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string area { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        public string birth { get; set; }
        //
        public string checkBit { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }
        //
        public string length { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public string sex { get; set; }
    }
}
