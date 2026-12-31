using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.MP
{
    public class GetParkingFeeInfoResponse : ResponseModel<ParkingFeeInfoResponseModel>
    {

    }

    public class GetParkingFeeInfoListResponse : PageResponseModel<ParkingFeeInfoResponseModel>
    {
    }

    public class ParkingFeeInfoResponseModel
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public string ParkName { get; set; }
        public string ParkingFeeInfo { get; set; }
    }
}
