using System;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Risk
{
    public class GiftRiskRecordModel
    {
        public string EventID { get; set; }
        public string OrderNo { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }
        public long GiftID { get; set; }
        public string GiftName { get; set; }
        public int Count { get; set; }
        public DateTime FirstRequestTime { get; set; }
        public int GiftPayType { get; set; }
        public DateTime QueryTime { get; set; }
        public bool HasResponse { get; set; }
        public string QueryID { get; set; }
        public DateTime? ResponseTime { get; set; }
        public int RiskLevel { get; set; }
        public string DisposalType { get; set; }
        public string DisposalMethod { get; set; }
        public DateTime? DisposalTime { get; set; }
        public string VerifyResult { get; set; }
        public string BlockMessage { get; set; }
        public decimal? PaidBonus { get; set; }
        public decimal? PaidMoney { get; set; }
        public decimal BlockedLossAmount { get; set; }
    }
}
