using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 微信支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxPayAccount: BasePayAccount
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 密钥，用于获取Accesstoken
        /// </summary>
        public string AppSecret { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }
        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 是否子账号
        /// </summary>
        public bool IsSubAccount { get; set; }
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
        /// 证书文件的string
        /// </summary>
        [BsonIgnore]
        public string CertificateString { get; set; }

        /// <summary>
        /// 证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }
        /// <summary>
        /// 是否第三方授权
        /// </summary>
        public bool Authed { get; set; }
        /// <summary>
        /// 子账号公众号APPID，用于公众号第三方授权
        /// </summary>
        public string SubMpAppId { get; set; }

        /// <summary>
        /// 服务商支付平台证书
        /// </summary>
        [BsonIgnore]
        public byte[] PlatformCert { get; set; }
        /// <summary>
        /// 服务商支付平台证书序列号
        /// </summary>
        [BsonIgnore]
        public string PlatformCertSerialNo { get; set; }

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
        public override string GetAppId()
        {
            return AppId;
        }

        public override string GetMchId()
        {
            return MchId;
        }

        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(AppId);
        public override string GetAppSecret()
        {
            return AppSecret;
        }

        public WxPayAccount Copy(PayChannel channel)
        {
            return new WxPayAccount
            {
                AppId = AppId,
                AppSecret = AppSecret,
                Authed = Authed,
                Certificate = Certificate,
                CertificatePwd = CertificatePwd,
                Channel = (int)channel,
                Description = Description,IconUrl = IconUrl,
                IsSubAccount = IsSubAccount,
                MchId = MchId,
                SubMpAppId = SubMpAppId,
                ParentAppId = ParentAppId,
                ParentMchId = ParentMchId,
                ParentPayKey = ParentPayKey,
                PayKey = PayKey,
                PayName = PayName,
                Version = Version,
            };
        }



        public override void SetConfigExt(PayAccountConfig.PayAccountConfigExt ext, int channel, ServiceAccount serviceAccount)
        {
            if (ext != null && channel== (int)PayChannel.WxPointNoSec)
            {
                if (ext.AccountExtGroup.WxMpPayAccountExt != null)
                {
                    this.PlatformCert = ext.AccountExtGroup.WxMpPayAccountExt.PlatformCert;
                    this.PlatformCertSerialNo = ext.AccountExtGroup.WxMpPayAccountExt.PlatformCertSerialNo;
                }
            }
            if (ParentMchId != null && serviceAccount != null && serviceAccount.ParentMchId == ParentMchId) {
                this.IsUsePayPub = serviceAccount.IsUsePayPub;
                this.PlatformPayPublicKey = serviceAccount.PlatformPayPublicKey;
                this.PlatformPayPubKeyId = serviceAccount.PlatformPayPubKeyId;
            }
        }
    }
}
