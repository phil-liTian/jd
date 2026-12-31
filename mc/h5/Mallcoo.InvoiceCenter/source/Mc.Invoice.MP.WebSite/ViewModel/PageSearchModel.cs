using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.InvoiceCenter.MP.WebSite.ViewModel
{
    public class PageSearchModel
    {
        public string jsFunc { get; set; }
        public int pageIndex { get; set; } = 1;
        public int pageSize { get; set; } = 10;
    }
}