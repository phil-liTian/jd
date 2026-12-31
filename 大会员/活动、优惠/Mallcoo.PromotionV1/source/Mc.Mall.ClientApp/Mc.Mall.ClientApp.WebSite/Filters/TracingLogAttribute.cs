using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Raven.Rpc.Tracing;

namespace Mc.Mall.ClientApp.WebSite.Filters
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

        /// <summary>
        /// TraceExtensionOnActionExecuted
        /// </summary>
        /// <param name="filterContext"></param>
        /// <param name="trace"></param>
        protected override void TraceExtensionOnActionExecuted(ActionExecutedContext filterContext, TraceLogs trace)
        {
            base.TraceExtensionOnActionExecuted(filterContext, trace);
            if (string.IsNullOrWhiteSpace(trace.SearchKey))
            {
                trace.SearchKey = string.Format("mid:{0}", Mobile.WebSite.Util.HttpContextData.MallID);
            }
        }

    }
}
