using Mc.Coupon.Weixin.WebApi.Core;
using System.Web.Http.Filters;

namespace Mc.Coupon.Weixin.WebApi
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new TracingLogAttribute());     
        }
    }
}
