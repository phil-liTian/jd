using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 订单
    /// </summary>
    public class ParkingReservationOrderModel
    {
        /// <summary>
        /// 预约时间
        /// </summary>
        public DateTime ReservationTime { get; set; }

        /// <summary>
        /// 预约失效时间
        /// </summary>
        public DateTime FailureTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public XTDParkingReservationOrderStatus Status { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 取消原因
        /// </summary>
        public string CancelReason { get; set; }
    }
}
