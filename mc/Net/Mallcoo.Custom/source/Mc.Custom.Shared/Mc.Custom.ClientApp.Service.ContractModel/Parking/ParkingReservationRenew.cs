using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationRenewRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string OrderNo { get; set; }
        public int Minute { get; set; }
        public Enum.Parking.ParkingReservationPayMethod PayMethod { get; set; }
        public string CallbackUrl { get; set; }
    }

    public class ParkingReservationRenewResponse : ResponseModel<ParkingReservationRenewModel>
    {

    }
    public class ParkingReservationRenewModel
    {
        public string PayOrderID { get; set; }
    }
}
