using Mc.Promotion.Service.ContractModel;
using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace Mc.Promotion.WebAPP.API.HostCore.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = Util.WebConfig.SystemID;
            this.systemName = Util.WebConfig.SystemName;
            this.environment = Util.WebConfig.EnvironmentType.ToString();
        }

        protected override void TraceExtensionOnActionExecuting(HttpActionContext actionContext, TraceLogs trace)
        {
            foreach (var arg in actionContext.ActionArguments)
            {
                var iKey = arg.Value as IRequestKey;
                if (iKey != null)
                {
                    trace.SearchKey = iKey.GetSearchKey();
                }
            }

            base.TraceExtensionOnActionExecuting(actionContext, trace);
        }
    }
}
