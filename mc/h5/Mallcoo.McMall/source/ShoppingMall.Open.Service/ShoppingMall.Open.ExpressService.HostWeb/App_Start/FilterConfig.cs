using ShoppingMall.Open.ExpressService.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Http.Filters;

namespace ShoppingMall.Open.ExpressService.HostWeb
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new TracingLogAttribute());
        }
    }
}
