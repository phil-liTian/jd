using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 微信商圈线下支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxMallOfflinePayAccount: BaseOfflinePayAccount
    {

        /// <summary>
        /// 服务商api证书密钥
        /// </summary>
        public string ApiSecretKey { get; set; }
        /// <summary>
        /// 证书
        /// </summary>
        public X509Certificate2 Certificate { get; set; }

        /// <summary>
        /// 服务商api证书
        /// </summary>
        public byte[] CertificateBytes { get; set; }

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
    }
}
