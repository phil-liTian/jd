using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class FeeCheckModel
    {
        public double ParkingTotalFee { get; set; }

        public double ParkingFee { get; set; }

        public int ParkingMinutes { get; set; }

    }

    public class GetFeeCheckRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long ParkID { get; set; }

        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}_{PlateNo}";
        }
    }

    public class GetFeeCheckResponse : ResponseModel<FeeCheckModel>
    {

    }
}
