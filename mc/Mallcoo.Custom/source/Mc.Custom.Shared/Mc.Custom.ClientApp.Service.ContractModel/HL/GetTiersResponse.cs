using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetTiersResponse : BaseResponse<GetTiersData>
    {
    }

    public class GetTiersData : BaseResponseDate
    {
        public List<Tier> TierList { get; set; }
    }

    public class Tier
    {
        public string TierCode { get; set; }
        public string TierName { get; set; }
    }
}
