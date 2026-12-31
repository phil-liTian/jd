using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRedemptionHistoryResponse : BaseResponse<GetRedemptionHistoryData>
    {
    }

    public class GetRedemptionHistoryData : BaseResponseDate
    {
        public int RecordCount { get; set; }
        public List<RedemptionListItem> RedemptionList { get; set; }
        public List<UnClaimedRedemptionListItem> UnClaimedRedemptionList { get; set; }
    }

    public class RedemptionListItem
    {
        public string RedempCode { get; set; }
        public string RewardCode { get; set; }
        public string RewardName { get; set; }
        public int Quantity { get; set; }
        public string ClaimTime { get; set; }
        public int DeductedPoints { get; set; }
        public int Status { get; set; }
        public string BookBeginDate { get; set; }
        public string BookEndDate { get; set; }
        public int ExchangeSource { get; set; }
        public int CanVoid { get; set; }
        public string RewardThumbnailUrl { get; set; }
        public string BusinessUnit { get; set; }
        public string RedempClause { get; set; }
    }

    public class UnClaimedRedemptionListItem
    {
        public string RedempCode { get; set; }
        public string RewardCode { get; set; }
        public string RewardName { get; set; }
        public int Quantity { get; set; }
        public string ClaimTime { get; set; }
        public int DeductedPoints { get; set; }
        public int Status { get; set; }
        public string BookBeginDate { get; set; }
        public string BookEndDate { get; set; }
        public int ExchangeSource { get; set; }
        public int CanVoid { get; set; }
        public string RewardThumbnailUrl { get; set; }
        public string RedempClause { get; set; }
    }
}
