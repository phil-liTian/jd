using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class ConfigResponse
    {
        /// <summary>
        /// 是否支持发票
        /// </summary>
        public bool SupportInvoice { get; set; }
        /// <summary>
        /// 是否支持开增值税发票
        /// </summary>
        public bool SupportVATInvoice { get; set; }

        /// <summary>
        /// 不支持开增值税发票提示
        /// </summary>
        public string VATInvoiceTips { get; set; }

       
    }
}
