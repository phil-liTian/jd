using Raven.Rpc.Tracing;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Filters;

namespace ShoppingMall.Task.Service.HostWeb.Filter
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
            IEnumerable<string> values = null;
            actionExecutedContext.Request?.Headers?.TryGetValues("RQ-time", out values);
            string nginxReqTime = values?.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(nginxReqTime))
            {
                trace.Extensions.Add("NginxReqTime", nginxReqTime);
            }

            base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);
        }
    }
}