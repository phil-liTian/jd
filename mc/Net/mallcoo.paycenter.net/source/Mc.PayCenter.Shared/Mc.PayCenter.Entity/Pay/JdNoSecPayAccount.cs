using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 京东免密的支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdNoSecPayAccount : BasePayAccount
    {
        /// <summary>
        /// 商户会员号
        /// </summary>
        public string MerId { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 支付密钥
        /// </summary>
        public string PayKey { get; set; }

        /// <summary>
        /// Api证书文件 ，即 PFX正式证书
        /// </summary>
        public byte[] Certificate { get; set; }
        /// <summary>
        /// Api证书文件的string
        /// </summary>
        public string CertificateString { get; set; }
        /// <summary>
        /// Api证书密钥
        /// </summary>
        public string CertificatePwd { get; set; }
        /// <summary>
        /// 代付证书文件即京东证书
        /// </summary>
        public byte[] AgreementCert { get; set; }
        /// <summary>
        /// 代付证书文件的string，即京东证书
        /// </summary>
        public string AgreementCertString { get; set; }
        /// <summary>
        /// 业务分类码(账户代扣支持白条必传)
        /// </summary>
        public string CategoryCode { get; set; }

        /// <summary>
        /// 业务模板号，用于代扣签约
        /// </summary>
        public string TemplateNo { get; set; }

        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MchId);

        /// <summary>
        ///  appid一般用作标志收款账户
        /// </summary>
        /// <returns></returns>
        public override string GetAppId()
        {
            return MerId;
        }

        public override string GetMchId()
        {
            return MchId;
        }
    }
}
