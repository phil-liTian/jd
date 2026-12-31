using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Mc.Park.DiscountService.HostCore.Filter
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = Util.Config.SystemID;
            this.systemName = Util.Config.SystemName;
            this.environment = Util.Config.EnvironmentType;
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
