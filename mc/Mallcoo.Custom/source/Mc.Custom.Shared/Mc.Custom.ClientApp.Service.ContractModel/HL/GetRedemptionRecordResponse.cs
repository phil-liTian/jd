using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRedemptionRecordResponse : BaseResponse<RedemptionRecordData>
    {

    }

    public class RedemptionRecordData : BaseResponseDate
    {
        public RedemptionRecordModel RedemptionRecord { get; set; }
    }

    public class RedemptionRecordModel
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
}
