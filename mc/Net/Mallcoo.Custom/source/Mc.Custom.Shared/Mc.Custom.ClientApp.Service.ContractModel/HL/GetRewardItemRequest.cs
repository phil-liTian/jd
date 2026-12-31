using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardItemRequest:RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public int PhoneCountryCode { get; set; } = 86;//国家电话代码
        public string MobileNumber { get; set; }
        public string RewardCode { get; set; }
        public string MallcooRewardCode { get; set; }
    }
}
