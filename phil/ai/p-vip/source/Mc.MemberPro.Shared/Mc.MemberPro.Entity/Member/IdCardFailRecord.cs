using MongoDB.Bson.Serialization.Attributes;
using System;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 身份证认证失败记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IdCardFailRecord : BaseMallEntity
    {
        /// <summary>
        /// 认证用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }
        /// <summary>
        /// 身份证号码
        /// </summary>
        public string IDNumber { get; set; }
        /// <summary>
        /// 错误码
        /// </summary>
        public int ErrorCode { get; set; }
        /// <summary>
        /// 错误原因
        /// </summary>
        public string ErrorReason { get; set; }
        /// <summary>
        /// 扩展信息，主要记录3rd返回等信息
        /// </summary>
        public string MessageExt { get; set; }
        /// <summary>
        /// 是否未知特殊错误：true|未知特殊错误,false|已知错误。默认为false
        /// </summary>
        public bool IsUnknowError { get; set; }
    }
}
