using System;
using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;

namespace Mc.ClientUser.Entity.AliPay
{
    [BsonIgnoreExtraElements]
    public class AliPayCardUpgradeManualOperation
    {
        public string ID { get; set; }
        public long LogID { get; set; }
        public string ReceiptID { get; set; }
        public long OperatorID { get; set; }
        public string Operator { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }
        public string Reason { get; set; }
        public ProcessState BeforeState { get; set; }
        public string BeforeOutcome { get; set; }
        public ProcessState AfterState { get; set; }
        public string AfterOutcome { get; set; }
        public string Error { get; set; }
    }
}
