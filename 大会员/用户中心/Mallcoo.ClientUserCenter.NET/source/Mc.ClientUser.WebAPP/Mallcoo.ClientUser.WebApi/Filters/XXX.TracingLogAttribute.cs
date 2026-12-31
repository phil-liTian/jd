//using Mc.ClientUser.API.HostCore.Lib;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web.Http.Controllers;
//using Raven.Rpc.Tracing;
//using System.Web.Http.Filters;

//namespace Mc.ClientUser.API.HostCore.Filters
//{
//    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
//    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
//    {
//        public TracingLogAttribute()
//        {
//            this.systemID = Lib.Config.SystemID;
//            this.systemName = Lib.Config.SystemName;
//            this.environment = Lib.Config.EnvironmentType;
//        }
//        //
//        // 参数:
//        //   actionContext:
//        public override void OnActionExecuting(HttpActionContext actionContext)
//        {
//            DateTime ds = DateTime.Now;
//            base.OnActionExecuting(actionContext);
//            DateTime de = DateTime.Now;
//            var mi = (int)(de - ds).TotalMilliseconds;
//            var trace = Raven.Rpc.Tracing.Util.TracingContextHelper.GetContextItem<Raven.Rpc.Tracing.TraceLogs>(Raven.Rpc.Tracing.Config.ServerRSKey);
//            trace.Extensions.Add("traceExecuting_time", "totle:" + mi + "ms"+",ds:" + ds.ToString() + ",de:" + de.ToString() );
//        }

//        protected override void TraceExtensionOnActionExecuted(HttpActionExecutedContext actionExecutedContext, TraceLogs trace)
//        {
//            IEnumerable<string> values = null;
//            actionExecutedContext.Request?.Headers?.TryGetValues("RQ-time", out values);
//            string nginxReqTime = values?.FirstOrDefault();
//            if (!string.IsNullOrWhiteSpace(nginxReqTime))
//            {
//                trace.Extensions.Add("NginxReqTime", nginxReqTime);
//            }

//            base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);
//        }

//    }
//}
