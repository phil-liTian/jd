using MongoDB.Bson.Serialization.Attributes;
using System.Security.Cryptography.X509Certificates;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 占位新的微信支付渠道，所使用的方法和原来的方法存在差异
    /// 只是用来判断
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxPayNewAccount : CombinePayAccount
    {
        /// <summary>
        /// 服务商appid
        /// </summary>
        public string ServiceAppId { get; set; }

        /// <summary>
        /// 支付账号的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// ApiV3密钥
        /// </summary>
        public string ApiV3SecretKey { get; set; }

        /// <summary>
        /// 服务商商户号
        /// </summary>
        public string ServiceMchNo { get; set; }

        ///// <summary>
        ///// 子商户号
        ///// </summary>
        //public string SubMchNo { get; set; }

        /// <summary>
        /// 平台证书
        /// </summary>
        public byte[] PlatformCert { get; set; }

        /// <summary>
        /// 平台证书序列号
        /// </summary>
        public string PlatformSerialNo { get; set; }

        /// <summary>
        /// 服务商api证书
        /// </summary>
        public byte[] CertificateBytes { get; set; }


        /// <summary>
        /// 服务商api证书密钥
        /// </summary>
        public string ApiSecretKey { get; set; }

        /// <summary>
        /// 证书
        /// </summary>
        public X509Certificate2 Certificate { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }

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
        /// 平台商户号
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            return ServiceMchNo;
        }

        public override string GetAppId()
        {
            return AppId;
        }

    }
}
