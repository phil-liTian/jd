using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 京东支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdPayAccount: BasePayAccount
    {
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchId { get; set; }

        /// <summary>
        /// 支付加密密钥
        /// </summary>
        public string DesPayKey { get; set; }

        /// <summary>
        /// 证书文件 
        /// </summary>
        public byte[] Certificate { get; set; }

        /// <summary>
        /// 证书文件的string
        /// </summary>
        public string CertificateString { get; set; }
      
        public override string GetMchId()
        {
            return MchId;
        }

        [BsonIgnore]
        public override bool Enabled
        {
            get
            {
                var mechId = GetMchId();
                return !string.IsNullOrEmpty(mechId);
            }
        }

        public JdPayAccount Copy(PayChannel channel)
        {
            return new JdPayAccount
            {
                MchId = MchId,
                DesPayKey = DesPayKey,
                Certificate = Certificate,
                Channel = (int)channel,
                Description = Description,IconUrl = IconUrl,
                PayName = PayName,
                Version = Version,
            };
        }
    }
}
