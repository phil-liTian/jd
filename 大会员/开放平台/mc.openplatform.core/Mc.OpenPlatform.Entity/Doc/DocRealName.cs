using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.OpenPlatform.Entity.Doc
{
    /// <summary>
    /// 文档平台实名认证表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DocRealName : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long DocUserID { get; set; }

        /// <summary>
        /// 认证类型 1:个人 2:企业
        /// </summary>
        public int AuthType { get; set; }

        /// <summary>
        /// 认证状态 0:未认证 1:已认证
        /// </summary>
        public int AuthStatus { get; set; }

        // ===== 个人认证字段 =====

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string RealName { get; set; }

        /// <summary>
        /// 证件类型 1:中国大陆二代居民身份证 2:港澳居民居住证 3:台湾居民居住证
        /// </summary>
        public int IdCardType { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IdCardNo { get; set; }

        // ===== 企业认证字段 =====

        /// <summary>
        /// 企业名称
        /// </summary>
        public string CompanyName { get; set; }

        /// <summary>
        /// 统一社会信用代码
        /// </summary>
        public string CreditCode { get; set; }

        /// <summary>
        /// 法定代表人
        /// </summary>
        public string LegalPerson { get; set; }

        /// <summary>
        /// 开户银行
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 银行账号
        /// </summary>
        public string BankAccount { get; set; }

        /// <summary>
        /// 验证金额（分）
        /// </summary>
        public int VerifyAmount { get; set; }

        /// <summary>
        /// 认证时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuthTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public DocRealName()
        {
            AuthStatus = 0;
            CreateTime = DateTime.Now;
        }
    }
}