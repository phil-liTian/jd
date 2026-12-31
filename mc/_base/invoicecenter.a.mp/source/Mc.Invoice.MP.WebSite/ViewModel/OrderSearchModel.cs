using Mc.InvoiceCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite.ViewModel
{
    public class OrderSearchModel : PageSearchModel
    {
        public long MallID { get; set; }
        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string InvoiceOrderNo { get; set; }

        public string BusinessOrderNo { get; set; }

        public BusinessType? BusinessType { get; set; }

        public string Buyer { get; set; }

        /// <summary>
        /// 税号
        /// </summary>
        public string RatNo { get; set; }

        public InvoiceStatus? InvoiceStatus { get; set; }

        public string OrderNo { get; set; }
    }
}