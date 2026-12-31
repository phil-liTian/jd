using Mc.PayCenter.Entity.Pay;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 支付宝小程序支付账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliMinPayAccount: AliPayAccount
    {
        /// <summary>
        /// 收款商户号appId
        /// </summary>
        public string MchAppId { get; set; }

        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MchAppId);
    }
}
