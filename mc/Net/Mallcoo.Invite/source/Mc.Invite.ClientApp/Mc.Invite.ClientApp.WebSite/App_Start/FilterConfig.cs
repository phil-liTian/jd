using Mc.Mobile.WebSite.Util.Filters;
using Mc.Invite.ClientApp.WebSite.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Raven.AspNet.MvcExtensions.Tracing;

namespace Mc.Invite.ClientApp.WebSite
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new GlobalConfigAttribute());
            filters.Add(new TracingAttribute());
        }
    }
}