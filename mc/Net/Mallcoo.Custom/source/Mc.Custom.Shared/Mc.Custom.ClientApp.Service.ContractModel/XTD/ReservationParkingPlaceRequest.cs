using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 预约车位
    /// </summary>
    public  class ReservationParkingPlaceRequest: VIPParkingAreaRequest
    {

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }
    }
}
