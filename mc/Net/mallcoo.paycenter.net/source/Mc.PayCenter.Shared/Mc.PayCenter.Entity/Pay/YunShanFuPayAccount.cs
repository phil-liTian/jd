using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 云闪付支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class YunShanFuPayAccount : BasePayAccount
    {


        /// <summary>
        /// 云闪付小程序APPID
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 支付加密密钥
        /// </summary>
        public string PayKey { get; set; }
        /// <summary>
        /// 商户代码
        /// </summary>
        public string MerId { get; set; }

        public string CertPwd { get; set; }

        /// <summary>
        /// 商户证书文件 
        /// </summary>
        public byte[] PrivateCert { get; set; }

        /// <summary>
        /// 商户证书文件的string
        /// </summary>
        [BsonIgnore]
        public string PrivateCertString { get; set; }

        /// <summary>
        /// 银联公钥证书 
        /// </summary>
        public byte[] PubCert { get; set; }

        /// <summary>
        /// 银联公钥证书文件的string
        /// </summary>
        [BsonIgnore]
        public string PubCertString { get; set; }
        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerId);


        public override string GetMchId()
        {
            return MerId;
        }

        public override string GetAppId()
        {
            return AppId;
        }
    }
}
