using System;
using Mc.Gift.MP.ContractModel.Base;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class GiftRiskRecordPageRequest : BasePageRequest
    {
        public string EventID { get; set; }
        public string QueryID { get; set; }
        public string GiftName { get; set; }
        public string OrderNo { get; set; }
        public long? UID { get; set; }
        public string Mobile { get; set; }
        public long? GiftID { get; set; }
        public int? RiskLevel { get; set; }
        public string DisposalType { get; set; }
        public string VerifyResult { get; set; }
        public bool? HasResponse { get; set; }
        public DateTime? QueryStartTime { get; set; }
        public DateTime? QueryEndTime { get; set; }
    }
}
