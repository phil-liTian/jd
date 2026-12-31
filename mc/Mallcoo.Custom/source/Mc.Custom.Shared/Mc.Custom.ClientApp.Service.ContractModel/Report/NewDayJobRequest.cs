using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Report
{
    /// <summary>
    /// 日报表参数
    /// </summary>
    public class NewDayJobRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 报表类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 报表参数
        /// </summary>
        public object ReportParam { get; set; }
    }
}
