using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    /// <summary>
    /// 支付宝账号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AliPayAccount: BasePayAccount
    {
        /// <summary>
        /// Appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerId { get; set; }
        /// <summary>
        /// 支付公钥
        /// </summary>
        public string PublicKey { get; set; }
        /// <summary>
        /// 支付私钥
        /// </summary>
        public string PrivateKey { get; set; }
        /// <summary>
        /// 是否使用RSA2签名
        /// </summary>
        public bool IsRsa2 { get; set; }
        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(AppId);

        public override string GetAppId()
        {
            return AppId;
        }

        public override string GetMchId()
        {
            return SellerId;
        }

        public AliPayAccount Copy(PayChannel channel)
        {
            return new AliPayAccount
            {
                AppId = AppId,
                Channel = (int)channel,
                Description = Description,
                IconUrl = IconUrl,
                PayName = "支付宝",
                PrivateKey = PrivateKey,
                PublicKey = PublicKey,
                SellerId = SellerId,
                Version = Version,
                IsRsa2 = IsRsa2,
            };
        }


    }
}
