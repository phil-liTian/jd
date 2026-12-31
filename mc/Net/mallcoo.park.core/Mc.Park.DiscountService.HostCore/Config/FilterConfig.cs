using Mc.Park.DiscountService.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;

namespace Mc.Park.DiscountService.HostCore.Config
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new CustomConfigAttribute());
            filters.Add(new TracingLogAttribute());
            filters.Add(new ExceptionProcessAttribute());
        }
    }
}