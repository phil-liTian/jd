using Mc.Custom.OpenAPI.HostWeb.Filter;
using Raven.AspNet.WebApiExtensions.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;

namespace Mc.Custom.OpenAPI.HostWeb.Config
{

    public class FilterConfig
    {
        public static void RegisterGlobalFilters(HttpFilterCollection filters)
        {
            filters.Add(new OpenApiBaseAttribute());
            filters.Add(new TracingAttribute());
            //filters.Add(new ExceptionProcessAttribute());
        }
    }
}