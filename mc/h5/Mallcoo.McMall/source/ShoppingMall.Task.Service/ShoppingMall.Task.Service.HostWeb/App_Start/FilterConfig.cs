using ShoppingMall.Task.Service.HostWeb.Filter;
using System.Web;
using System.Web.Http.Filters;
using System.Web.Mvc;

namespace ShoppingMall.Task.Service.HostWeb
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new TracingLogAttribute());
            filters.Add(new ExceptionAttribute());
        }
    }
}
