using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YuYuan
{
    /// <summary>
    /// 小电充电宝
    /// </summary>
    public class BusinessSourceDataModel
    {
        /// <summary>
        /// 设备号
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
    }
}
