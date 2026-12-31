using OuterApi.Filters;
using System.Web;
using System.Web.Http.Filters;
using System.Web.Mvc;

namespace OuterApi
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            //filters.Add(new HandleErrorAttribute());
            filters.Add(new TracingLogAttribute());
            filters.Add(new BasicConfigInitAttribute());
            filters.Add(new ExceptionProcessAttribute());
        }
    }
}
