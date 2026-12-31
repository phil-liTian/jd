using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Apply
{
    /// <summary>
    /// 微信电商收付通所使用的进件账号
    /// </summary>
    public class WxBusinessApplyAccount: BaseApplyAccount
    {
        /// <summary>
        /// 平台账号ID
        /// </summary>
        public long PAccountId { get; set; }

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
