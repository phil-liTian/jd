using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.Open.Business.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http.Filters;
using Raven.Rpc.Tracing;

namespace ShoppingMall.Open.ExpressService.HostWeb.Filters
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
            base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);

            trace.SearchKey = TracingLogUtil.GetSearchKey(trace.SearchKey, trace.Extensions);
        }
    }
}