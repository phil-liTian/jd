using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;
using WuYue.WeChat.API.Filter;

namespace WuYue.WeChat.API.Config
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