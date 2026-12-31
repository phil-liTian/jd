using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardRedemptionRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public int PhoneCountryCode { get; set; } = 86;//国家电话代码
        public string MobileNumber { get; set; }
        public string RedempRequestCode { get; set; }
        public List<RedemptionRewardListItem> RewardList { get; set; }
        public string RewardCode { get; set; }
        public int RewardQuantity { get; set; }
    }

    public class RedemptionRewardListItem
    {
        public string RewardCode { get; set; }
        public int Quantity { get; set; }
    }
}
