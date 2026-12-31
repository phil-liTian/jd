using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Gift.Entity
{
    [BsonIgnoreExtraElements]
    public class GiftRiskRule : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public bool IsEnabled { get; set; }
        public bool IsDeleted { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        public List<GiftRiskRuleGift> Gifts { get; set; } = new List<GiftRiskRuleGift>();
        public List<GiftRiskRuleLevel> Levels { get; set; } = new List<GiftRiskRuleLevel>();

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        public string Creator { get; set; }
        public string Updator { get; set; }
        public long CreatorID { get; set; }
        public long UpdatorID { get; set; }
    }

    public class GiftRiskRuleGift
    {
        public long GiftID { get; set; }
        public string GiftName { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal LossAmount { get; set; }
    }

    public class GiftRiskRuleLevel
    {
        public int RiskLevel { get; set; }
        public string DisposalType { get; set; }
        public string BlockMessage { get; set; }
    }
}
