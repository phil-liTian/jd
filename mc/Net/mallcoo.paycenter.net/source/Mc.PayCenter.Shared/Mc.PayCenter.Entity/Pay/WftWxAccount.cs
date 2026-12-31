using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class WftWxAccount:BasePayAccount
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
    }
}
