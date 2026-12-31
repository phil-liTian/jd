using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http.Filters;
using Raven.Rpc.Tracing;

namespace Mc.Mall.Service.HostCore.Filter
{
    /// <summary>
    /// 页面管理专用
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class PageTracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
    {
        public PageTracingLogAttribute()
        {
            this.systemID = Util.WebConfig.SystemID;
            this.systemName = Util.WebConfig.SystemName;
            this.environment = Util.WebConfig.EnvironmentType;
        }

        protected override void TraceExtensionOnActionExecuted(HttpActionExecutedContext actionExecutedContext, TraceLogs trace)
        {
            if (actionExecutedContext.ActionContext.ActionDescriptor.ActionName.ToLower() != "getpagejson")
            {
                base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);
                return;
            }

            //getpagejson处理
            var responseModel = ((System.Net.Http.ObjectContent)actionExecutedContext.Response.Content).Value as Mc.Mall.Service.ContractModel.ResponseModel<string>;
            if (responseModel != null && !string.IsNullOrEmpty(responseModel.Data))
            {
                var originData = responseModel.Data;
                responseModel.Data = $"(ignored, length:{originData.Length})";

                base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);
                responseModel.Data = originData;//还原data以便正确返回
            }
        }
    }
}
