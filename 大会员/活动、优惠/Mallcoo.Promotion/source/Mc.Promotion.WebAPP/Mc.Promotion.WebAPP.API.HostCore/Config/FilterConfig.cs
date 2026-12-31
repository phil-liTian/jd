using Mc.Mobile.API.Util.Filters;
using Mc.Promotion.WebAPP.API.HostCore.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;

namespace Mc.Promotion.WebAPP.API.HostCore
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new GlobalConfigAttribute());
            filters.Add(new TracingLogAttribute());
            filters.Add(new CustomExceptionAttribute());
        }
    }
}
