using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.Pay
{
    [BsonIgnoreExtraElements]
    public class AllInSharingAccount : CombinePayAccount
    {

        public string OrgId { get; set; }
    }
}
