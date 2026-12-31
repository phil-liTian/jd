using System;
using System.Web.Mvc;
using Raven.Rpc.Tracing;
using Mc.MPUserIdentity.AuthService.Client;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Filters
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class TracingLogAttribute : Raven.AspNet.MvcExtensions.Tracing.TracingAttribute
    {
        public TracingLogAttribute()
        {
            this.systemID = Core.WebConfig.SystemID;
            this.systemName = Core.WebConfig.SystemName;
            this.environment = Core.WebConfig.EnvironmentType;
        }

        protected override void TraceExtensionOnActionExecuted(ActionExecutedContext filterContext, TraceLogs trace)
        {
            if (filterContext.Controller is Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize)
            {
                var authorize = (Mc.MPUserIdentity.AuthService.Client.Auth.IAuthorize) filterContext.Controller;
                if (authorize!= null && authorize.Identity != null && authorize.Identity.CMSUser != null)
                {
                    trace.Extensions.Add("CMSUser", new
                    {
                        authorize.Identity.CMSUser.ID,
                        authorize.Identity.CMSUser.Name
                    });
                }
            }
            else
            {
                trace.Extensions.Add("CMSUser_Token", WebSiteAuth.GetToken());
            }
            base.TraceExtensionOnActionExecuted(filterContext, trace);
        }

    }
}
