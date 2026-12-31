using Mc.Mall.MP.WebSite;
using Mc.Mall.MP.WebSite.Controllers;
using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.Mall.MP.WebSite.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.MvcExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = WebConfig.SystemID;
            this.systemName = WebConfig.SystemName;
            this.environment = WebConfig.EnvironmentType;
        }

        protected override void TraceExtensionOnActionExecuting(ActionExecutingContext filterContext, TraceLogs trace)
        {
            var control = filterContext.Controller as BaseController;
            var request = filterContext.HttpContext.Request;
            foreach (var arg in request.Url.Query.Replace("?", "").Split('&')) //a=1&b=2;
            {
                if (string.Equals(arg.Split('=')[0], "mallid", StringComparison.InvariantCultureIgnoreCase))
                {
                    trace.SearchKey = arg.Split('=')[1];
                    break;
                }
            }
            if (control.Identity != null && control.Identity.CMSUser != null)
            {
                trace.Extensions.Add("CMSUser", new { control.Identity.CMSUser.ID, control.Identity.CMSUser.Name });
            }
            else
            {
                trace.Extensions.Add("CMSUser_Token", MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken());
            }

            base.TraceExtensionOnActionExecuting(filterContext, trace);
        }

    }

}
