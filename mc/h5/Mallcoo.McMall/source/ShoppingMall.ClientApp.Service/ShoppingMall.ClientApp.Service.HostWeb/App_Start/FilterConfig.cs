using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new GlobalConfigAttribute());

            filters.Add(new CustomConfigurationAttribute());

            filters.Add(new TracingLogAttribute());
        }
    }
}