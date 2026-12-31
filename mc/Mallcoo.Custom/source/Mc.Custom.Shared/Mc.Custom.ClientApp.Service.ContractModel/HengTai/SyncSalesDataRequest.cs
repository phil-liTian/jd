using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HengTai
{
    /// <summary>
    /// 销售数据上报
    /// </summary>
    public class SyncSalesDataRequest:BaseMallIdRequest
    {
        /// <summary>
        /// 门店编码
        /// </summary>
        public string V_Mktid { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}
