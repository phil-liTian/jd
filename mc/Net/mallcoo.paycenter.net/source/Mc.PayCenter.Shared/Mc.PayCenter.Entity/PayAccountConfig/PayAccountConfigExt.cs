using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    /// <summary>
    /// 支付账号扩展信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayAccountConfigExt : IEntity<string>
    {
        /// <summary>
        /// 主键 accountId
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        public PayAccountExtGroup AccountExtGroup { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

    }

    [BsonIgnoreExtraElements]
    public class PayAccountExtGroup
    {
        public CmbPayAccountExt CmbPayAccountExt { get; set; }

        /// <summary>
        /// 微信服务商扩展信息
        /// </summary>
        public WxMpPayAccountExt WxMpPayAccountExt { get; set; }
    }

    /// <summary>
    /// 招商银行扩展实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CmbPayAccountExt
    {
        /// <summary>
        /// 支付公钥
        /// </summary>
        public string PublicKey { get; set; }

    }

    /// <summary>
    /// 微信公众号账号扩展实体
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMpPayAccountExt
    {
        /// <summary>
        /// 服务商支付平台证书
        /// </summary>
        public byte[] PlatformCert { get; set; }
        /// <summary>
        /// 服务商支付平台证书序列号
        /// </summary>
        public string PlatformCertSerialNo { get; set; }
    }
}
