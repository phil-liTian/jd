using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
{
    public class RefreshInvoiceRequest :  BaseRequestModel
    {
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

    }
}
