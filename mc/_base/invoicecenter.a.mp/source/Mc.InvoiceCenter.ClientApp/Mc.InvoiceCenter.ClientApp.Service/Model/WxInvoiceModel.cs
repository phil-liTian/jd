using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.InvoiceCenter.ClientApp.Service.Model
{
    public class UploadPdfRes : BaseResponse
    {
        public string s_media_id { get; set; }
    }

    public class UploadImageRes : BaseResponse
    {
        public string url { get; set; }
    }

    public class BaseResponse
    {
        public int errcode { get; set; }
        public string errmsg { get; set; }
    }

    public class S_pappidRes: BaseResponse
    {
        public string invoice_url { get; set; }
    }

    public class TemplateRes : BaseResponse
    {
        public string card_id { get; set; }
    }

    public class InsertInvoiceRes : BaseResponse
    {
        /// <summary>
        /// 发票code
        /// </summary>
        public string code { get; set; }

        public string openid { get; set; }
    }

    public class WxAuthRes : BaseResponse
    {
        public string invoice_status { get; set; }
    }
}
