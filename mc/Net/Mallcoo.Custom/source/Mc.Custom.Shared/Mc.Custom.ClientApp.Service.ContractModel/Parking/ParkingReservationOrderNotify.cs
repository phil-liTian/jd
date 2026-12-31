using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Parking
{
    public class ParkingReservationOrderNotifyRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 通知类型
        /// </summary>
        public Enum.Parking.ParkingReservationNotifyType NotifyType { get; set; }
    }

    public class ParkingReservationOrderNotifyResponse : ResponseModel
    {
        public ParkingReservationOrderNotifyResponse()
        {
            Code = 1;
        }
    }
}
