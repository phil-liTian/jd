using Mc.Coupon.Weixin.Task.HostWeb.Filters;
using System.Web.Http.Filters;

namespace Mc.Coupon.Weixin.Task.HostWeb
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            //日志调用链初始化
            filters.Add(new TracingLogAttribute());
        }
    }
}
