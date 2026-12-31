using ShoppingMall.CMS.Service.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.Http.Filters;

namespace ShoppingMall.CMS.Service.HostWeb
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new TracingLogAttribute());
        }
    }
}
