using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class ParkingReservationSendOldOrderToBIRequest : RequestModel
    {
        public long MallID { get; set; }
        public long? OrderId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public IEnumerable<Enum.XTD.XTDParkingReservationOrderStatus> Status { get; set; }
    }
}
