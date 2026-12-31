using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 江苏银行一码付支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JsbPayAccount : BasePayAccount
    {
        /// <summary>
        /// 微信公众号AppId
        /// </summary>
        public string WxAppId { get; set; }

        /// <summary>
        /// 商户UUID
        /// </summary>
        public string MerUuId { get; set; }
        /// <summary>
        /// 商户证书密码
        /// </summary>
        public string CertPassword { get; set; }

        /// <summary>
        /// 商户证书文件 
        /// </summary>
        public byte[] Certificate { get; set; }

        /// <summary>
        /// 商户证书文件的string
        /// </summary>
        [BsonIgnore]
        public string CertificateString { get; set; }

        /// <summary>
        /// 银行公钥证书 
        /// </summary>
        public byte[] BankPubCert { get; set; }

        /// <summary>
        /// 银行公钥证书文件的string
        /// </summary>
        [BsonIgnore]
        public string BankPubCertString { get; set; }

        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerUuId);

        /// <summary>
        /// 获取AppId
        /// </summary>
        /// <returns></returns>
        public override string GetAppId()
        {
            return "";
        }
        /// <summary>
        /// 获取商户Id
        /// </summary>
        /// <returns></returns>
        public override string GetMchId()
        {
            return MerUuId;
        }
    }
}
