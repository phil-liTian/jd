using Mc.ClientUser.MP.HostApi.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.AspNetCore.WebApiExtensions.Tracing;

namespace Mc.ClientUser.MP.HostApi.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class TracingLogAttribute : TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = WebConfig.SystemID;
            this.systemName = WebConfig.SystemName;
            this.environment = WebConfig.EnvironmentType;
        }
        protected override void TraceExtensionOnActionExecuted(ActionExecutedContext filterContext, Raven.Rpc.Tracing.TraceLogs trace)
        {
            var control = filterContext.Controller as BaseApiController;
            if (control.Identity != null && control.Identity.CMSUser != null)
            {
                trace.Extensions.Add("CMSUser", new { control.Identity.CMSUser.ID, control.Identity.CMSUser.Name });
            }
            else
            {
                trace.Extensions.Add("CMSUser_Token", MPUserIdentity.AuthService.Client.WebSiteAuth.GetToken());
            }
            base.TraceExtensionOnActionExecuted(filterContext, trace);
        }
    }
}