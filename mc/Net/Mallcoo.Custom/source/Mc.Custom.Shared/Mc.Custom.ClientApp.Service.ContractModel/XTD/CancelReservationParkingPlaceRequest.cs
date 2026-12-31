using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 取消预约车位
    /// </summary>
    public class CancelReservationParkingPlaceRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 订单ID 
        /// </summary>
        public long  OrderId { get; set; }
        /// <summary>
        /// 取消原因
        /// </summary>
        public string CancelReason { get; set; }
    }
}
