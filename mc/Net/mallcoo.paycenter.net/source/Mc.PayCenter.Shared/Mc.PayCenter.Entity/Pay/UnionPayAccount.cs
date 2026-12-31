using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class UnionPayAccount:BasePayAccount
    {
        public string MerId { get; set; }
        public byte[] CertBytes { get; set; }
        public string CertPwd { get; set; }
        public string PublicKey { get; set; }
        [BsonIgnore]
        public override bool Enabled => !string.IsNullOrWhiteSpace(MerId);
        public override string GetAppId()
        {
            return MerId;
        }

        public override string GetMchId()
        {
            return MerId;
        }
    }
}
