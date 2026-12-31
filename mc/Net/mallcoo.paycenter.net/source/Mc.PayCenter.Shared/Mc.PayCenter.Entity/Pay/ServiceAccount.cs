using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Pay
{

    [BsonIgnoreExtraElements]
    public class ServiceAccount:IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 服务商号appid
        /// </summary>
        public string ParentAppId { get; set; }
        /// <summary>
        /// 服务商号支付秘钥
        /// </summary>
        public string ParentPayKey { get; set; }
        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ParentMchId { get; set; }
        /// <summary>
        /// 证书文件 
        /// </summary>
        public byte[] Certificate { get; set; }
        /// <summary>
        /// 证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }

        /// <summary>
        /// 是否使用支付公钥
        /// </summary>
        public bool IsUsePayPub { get; set; }

        /// <summary>
        /// 微信支付公钥
        /// </summary>
        public string PlatformPayPublicKey { get; set; }

        /// <summary>
        /// 微信支付公钥Id
        /// </summary>
        public string PlatformPayPubKeyId { get; set; }

        /// <summary>
        /// 创建者用户ID
        /// </summary>
        public long CreateUserId { get; set; }
        /// <summary>
        /// 创建者
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///最后更新者用户ID
        /// </summary>
        public long UpdateUserId { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 最后修改者
        /// </summary>
        public string Updator { get; set; }
    }
}
