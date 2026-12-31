using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 卓悦汇账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InJoyPayAccount: BasePayAccount
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 分配的商户号
        /// </summary>
        public string MerchantNo { get; set; }
        /// <summary>
        /// 支付公钥证书
        /// </summary>
        public byte[] PublicCert { get; set; }
        /// <summary>
        /// 支付私钥证书
        /// </summary>
        public byte[] PrivateCert { get; set; }
        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(AppId);

        public override string GetAppId()
        {
            return AppId;
        }

        public override string GetMchId()
        {
            return MerchantNo;
        }
    }
}
