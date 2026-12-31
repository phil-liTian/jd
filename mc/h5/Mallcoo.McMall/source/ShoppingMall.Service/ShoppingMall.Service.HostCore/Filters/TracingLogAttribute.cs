using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.Tracing;
using System.Web.Http.Filters;
using ShoppingMall.Service.Core;
using ShoppingMall.General;

namespace ShoppingMall.Service.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = WebConfig.SystemID;
            this.systemName = WebConfig.SystemName;
            this.environment = WebConfig.EnvironmentType.ToString();
        }

        protected override void TraceExtensionOnActionExecuted(HttpActionExecutedContext actionExecutedContext, TraceLogs trace)
        {
            base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);

            trace.SearchKey = TracingLogUtil.GetSearchKey(trace.SearchKey, trace.Extensions);
        }
    }
}