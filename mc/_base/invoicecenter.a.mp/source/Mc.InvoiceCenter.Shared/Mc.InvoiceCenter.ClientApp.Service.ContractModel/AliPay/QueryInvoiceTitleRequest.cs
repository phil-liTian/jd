using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel.AliPay
{
    /// <summary>
    /// 
    /// </summary>
    public class QueryInvoiceTitleRequest : BaseRequestModel
    {
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"MallID:{MallID}";
        }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string UserID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string Dynamic { get; set; }
    }
}
