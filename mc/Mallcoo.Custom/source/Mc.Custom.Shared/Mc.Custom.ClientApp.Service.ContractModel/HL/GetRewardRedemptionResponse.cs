using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardRedemptionResponse : BaseResponse<RewardRedemptionData>
    {
    }
    public class RewardRedemptionData : BaseResponseDate
    {
        public int AvailablePoints { get; set; }
        public int RedeemedPoints { get; set; }
        public List<RedempResultListItem> RedempResultList { get; set; }
    }

    public class RedempResultListItem
    {
        public string RedempCode { get; set; }
        public string RewardCode { get; set; }
        public string CreateTime { get; set; }
        public int RedempResultFlag { get; set; }
        public string RedempResultMessage { get; set; }
    }
}
