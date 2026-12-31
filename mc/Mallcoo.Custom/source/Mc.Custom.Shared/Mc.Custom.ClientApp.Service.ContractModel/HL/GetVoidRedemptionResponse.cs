using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetVoidRedemptionResponse : BaseResponse<VoidRedemptionData>
    {

    }

    public class VoidRedemptionData : BaseResponseDate
    {
        public int AvailablePoints { get; set; }
        public int RedeemedPoints { get; set; }
        public int RefundablePoints { get; set; }
        public int UnRefundablePoints { get; set; }
        public string UnRefundableReason { get; set; }
    }

}
