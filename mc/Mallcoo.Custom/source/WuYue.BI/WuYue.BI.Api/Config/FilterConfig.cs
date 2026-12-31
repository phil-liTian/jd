using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using WuYue.BI.Api.Filter;

namespace WuYue.BI.Api.Config
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new BiConfigAttribute());
            filters.Add(new TracingLogAttribute());
        }
    }
}