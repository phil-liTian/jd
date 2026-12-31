using System.Web;
using System.Web.Http.Filters;

namespace ShoppingMall.ClientApp.Service.InsideHost
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            //filters.Add(new HandleErrorAttribute());
        }
    }
}
