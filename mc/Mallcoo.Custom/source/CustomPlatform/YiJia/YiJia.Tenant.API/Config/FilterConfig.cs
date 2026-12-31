using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using YiJia.Tenant.API.Filter;

namespace YiJia.Tenant.API.Config
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new ConfigAttributeAttribute());
            filters.Add(new TracingLogAttribute());
        }
    }
}