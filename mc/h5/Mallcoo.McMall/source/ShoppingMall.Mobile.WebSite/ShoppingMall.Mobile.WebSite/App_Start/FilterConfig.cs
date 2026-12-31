using UtilFilter= Mc.Mobile.WebSite.Util.Filters;
using ShoppingMall.Mobile.WebSite.Filters;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.Mobile.WebSite
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new GlobalConfigAttribute());

            filters.Add(new UtilFilter.GlobalConfigAttribute());

            filters.Add(new ExceptionProcessAttribute());

            filters.Add(new TracingLogAttribute());
        }
    }
}