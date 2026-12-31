using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.Model
{
    public class WxInvoiceTemplate
    {
        public InvoiceInfo invoice_info { get; set; }
    }


    public class InvoiceInfo
    {
        /// <summary>
        /// 收款方（开票方）全称
        /// </summary>
        public string payee { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public string type { get; set; }

        public TemplateBaseInfo base_info { get; set; }
    }

    public class TemplateBaseInfo
    {
        /// <summary>
        /// 发票商家 LOGO
        /// </summary>
        public string logo_url { get; set; }

        /// <summary>
        /// 商户简称
        /// </summary>
        public string title { get; set; }
    }
}
