using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Gift.Entity
{
    [BsonIgnoreExtraElements]
    public class GiftRiskRecord : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        public long GiftID { get; set; }
        public string GiftName { get; set; }
        public int Count { get; set; }
        public int GiftPayType { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FirstRequestTime { get; set; }
        public long? OrderID { get; set; }
        public string OrderNo { get; set; }
        public long RuleID { get; set; }
        public List<GiftRiskRuleLevel> RuleLevels { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal LossAmount { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime QueryTime { get; set; }
        public bool HasResponse { get; set; }
        public string QueryID { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ResponseTime { get; set; }
        public int RiskLevel { get; set; }
        public string DisposalType { get; set; }
        public string DisposalMethod { get; set; }
        public string BlockMessage { get; set; }
        public string VerifyResult { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DisposalTime { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? PaidBonus { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal? PaidMoney { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal BlockedLossAmount { get; set; }
    }
}
