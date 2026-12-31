using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationNotEnterOrderNotifyRequest:RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string OrderNo { get; set; }
        /// <summary>
        /// 车场区域编号
        /// </summary>
        public string ParkAreaCode { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        public DateTime Time { get; set; }
    }
}
