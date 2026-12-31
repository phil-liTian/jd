using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Raven.Rpc.Tracing;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Filter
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

        protected override void TraceExtensionOnActionExecuting(HttpActionContext actionContext, TraceLogs trace)
        {
            base.TraceExtensionOnActionExecuting(actionContext, trace);
        }

        protected override void TraceExtensionOnActionExecuted(HttpActionExecutedContext actionExecutedContext, TraceLogs trace)
        {
            base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);
        }

    }
}
