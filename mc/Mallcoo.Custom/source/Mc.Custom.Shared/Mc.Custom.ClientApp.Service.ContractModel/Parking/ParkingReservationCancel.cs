using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationCancelRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string OrderNo { get; set; }
    }

    public class ParkingReservationCancelResponse : ResponseModel
    {
        public ParkingReservationCancelResponse()
        {
            Code = 1;
        }
    }
    public class ParkingReservationCancelModel
    {
        public string PayOrderID { get; set; }
    }
}
