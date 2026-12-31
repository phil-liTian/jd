using Mc.Coupon.Weixin.WebService.Core;
using System.Web.Http.Filters;

namespace Mc.Coupon.Weixin.WebService
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new TracingLogAttribute());
        }
    }
}
