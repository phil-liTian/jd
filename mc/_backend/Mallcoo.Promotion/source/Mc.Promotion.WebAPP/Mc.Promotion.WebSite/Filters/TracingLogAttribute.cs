using Mc.Promotion.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Mc.Promotion.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.MvcExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = WebConfig.SystemID;
            this.systemName = WebConfig.SystemName;
            this.environment = Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
        }

        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            base.OnActionExecuted(filterContext);
        }
    }
}