using Mc.Promotion.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace Mc.Promotion.Service.HostCore.App_Start
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new TracingLogAttribute());
            filters.Add(new CustomConfigAttribute());
        }
    }
}
