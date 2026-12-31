using ShoppingMall.Mobile.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Raven.Rpc.Tracing;

namespace ShoppingMall.Mobile.WebSite.Filters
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

        protected override void TraceExtensionOnActionExecuted(ActionExecutedContext filterContext, TraceLogs trace)
        {
            base.TraceExtensionOnActionExecuted(filterContext, trace);
            if (string.IsNullOrEmpty(trace.SearchKey))
            {
                trace.SearchKey = string.Format("mid:{0}", HttpContextData.MallID);
            }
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