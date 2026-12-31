using Mc.Mobile.WebSite.Util.Filters;
using Mc.Promotion.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Promotion.WebSite.App_Start
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new GlobalConfigAttribute());
            filters.Add(new TracingLogAttribute());
        }
    }
}