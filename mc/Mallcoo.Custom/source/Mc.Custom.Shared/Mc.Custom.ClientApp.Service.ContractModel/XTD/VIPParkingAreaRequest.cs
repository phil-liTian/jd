using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取预约区域配置
    /// </summary>
    public class VIPParkingAreaRequest : BaseMallIdRequest
    {
        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkID { get; set; }
        /// <summary>
        /// 预约区域ID
        /// </summary>
        public long? AreaID { get; set; }
    }
}
