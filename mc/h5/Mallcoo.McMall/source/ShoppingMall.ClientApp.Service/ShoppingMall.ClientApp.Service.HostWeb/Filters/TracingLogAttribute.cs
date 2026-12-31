using Raven.Rpc.Tracing;
using ShoppingMall.ClientApp.Service.HostWeb.Controllers;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using ShoppingMall.ClientApp.Service.HostWeb.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace ShoppingMall.ClientApp.Service.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = Core.WebConfig.SystemID;
            this.systemName = Core.WebConfig.SystemName;
            this.environment = Core.WebConfig.EnvironmentType.ToString();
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
