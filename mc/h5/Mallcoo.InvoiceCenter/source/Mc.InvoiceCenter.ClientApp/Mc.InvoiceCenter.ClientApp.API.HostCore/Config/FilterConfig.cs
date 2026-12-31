using Mc.InvoiceCenter.ClientApp.API.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Config
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new InvoiceCenterConfigAttribute());
            filters.Add(new TracingLogAttribute());
            filters.Add(new ExceptionAttribute());
        }
    }
}
