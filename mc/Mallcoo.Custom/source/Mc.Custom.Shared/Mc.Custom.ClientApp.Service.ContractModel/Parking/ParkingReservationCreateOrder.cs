using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationCreateOrderRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string ParkAreaCode { get; set; }
        public string PlateNo { get; set; }
        public int Minute { get; set; }
        public Enum.Parking.ParkingReservationPayMethod PayMethod { get; set; }
        public Mc.Mall.Enum.PayType MyProperty { get; set; }
        public string CallbackUrl { get; set; }
    }

    public class ParkingReservationCreateOrderResponse : ResponseModel<ParkingReservationCreateOrderModel>
    {
    }
    public class ParkingReservationCreateOrderModel
    {
        public string PayOrderID { get; set; }
    }
}
