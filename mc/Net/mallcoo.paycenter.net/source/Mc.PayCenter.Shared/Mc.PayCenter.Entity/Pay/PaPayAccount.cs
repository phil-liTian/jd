using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PayChannels;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class PaPayAccount: BasePayAccount
    {
        public string MerId { get; set; }
        public string PayKey { get; set; }
        public string Icon { get; set; }
        public string Name { get; set; }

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
