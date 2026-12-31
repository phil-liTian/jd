//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web.Http.Controllers;
//using System.Web.Http.Filters;
//using Raven.Rpc.Tracing;

//namespace Mc.Incentive.Service.HostCore.Filter
//{
//    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
//    public class TracingLogAttribute : Raven.AspNet.WebApiExtensions.Tracing.TracingAttribute
//    {
//        private string paramsKey = "Params";
//        private int paramsSize = 500;
//        public TracingLogAttribute()
//        {
//            this.systemID = Core.WebConfig.SystemID;
//            this.systemName = Core.WebConfig.SystemName;
//            this.environment = Core.WebConfig.EnvironmentType.ToString();
//        }

//        protected override void TraceExtensionOnActionExecuted(HttpActionExecutedContext actionExecutedContext, TraceLogs trace)
//        {
//            base.TraceExtensionOnActionExecuted(actionExecutedContext, trace);
//            if (!string.IsNullOrEmpty(trace.SearchKey) || trace.Extensions == null || !trace.Extensions.ContainsKey(paramsKey))
//            {
//                return;
//            }
//            string param = string.Empty;
//            try
//            {
//                var paramObj = trace.Extensions[paramsKey];
//                if (paramObj == null)
//                {
//                    return;
//                }
//                param = paramObj.ToString();
//                if (param.Length > paramsSize)
//                {
//                    param = param.Substring(0, paramsSize);
//                }
//                param = param.Replace("\"", "").Replace("/", "").Replace("?", "").TrimStart('{').TrimEnd('}');
//            }
//            catch { }
//            trace.SearchKey = string.Format("{0}", param);
//        }
//    }
//}
