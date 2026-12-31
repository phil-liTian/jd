using Mc.Custom.ClientApp.API.HostCore.Util;
using Raven.Rpc.IContractModel;
using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Mc.Custom.ClientApp.API.HostCore.Filter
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


        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            base.OnActionExecuting(actionContext);
        }
        //public override async Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        //{
        //    var controller = actionContext.ControllerContext.Controller as Controllers.BaseApiController;
        //    Dictionary<string, object> dics = new Dictionary<string, object>();
        //    if (controller != null)
        //    {
        //        ResponseModel<long, int> res = new ResponseModel<long, int>();
        //        if (!string.IsNullOrEmpty(controller.UserToken))
        //        {
        //            res = controller.UserToken.IndexOf(',') > -1
        //                ? await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(controller.UserToken, controller.ProjectType)
        //                : await ClientUser.Auth.CacheClient.UserAuthClient.GetUIDByTokenAsync(controller.UserToken);
        //            if (res.Data > 0)
        //            {
        //                HttpContextData.SetUID(actionContext.Request, res.Data);
        //            }
        //            else
        //            {
        //                HttpContextData.SetUID(actionContext.Request, 0);
        //            }
        //        }
        //        else
        //        {
        //            HttpContextData.SetUID(actionContext.Request, 0);
        //        }

        //        if (actionContext.ActionArguments.Count > 0)
        //        {
        //            foreach (var dic in actionContext.ActionArguments)
        //            {
        //                var baserequest = dic.Value as Mc.Custom.ClientApp.Service.ContractModel.BaseRequest;
        //                if (baserequest != null)
        //                {
        //                    controller.SetDefaultVal(baserequest);
        //                }
        //            }
        //        }
        //    }
        //    await base.OnActionExecutingAsync(actionContext, cancellationToken);
        //}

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
