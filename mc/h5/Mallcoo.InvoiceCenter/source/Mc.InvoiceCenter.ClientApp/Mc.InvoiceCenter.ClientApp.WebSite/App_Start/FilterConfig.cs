using Mc.InvoiceCenter.ClientApp.WebSite.Filters;
using Mc.Mobile.WebSite.Util.Filters;
using System.Web;
using System.Web.Mvc;

namespace Mc.InvoiceCenter.ClientApp.WebSite
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new GlobalConfigAttribute());
            //filters.Add(new TracingLogAttribute());
        }
    }
}
