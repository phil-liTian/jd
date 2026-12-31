using Mc.Settlement.Code;
using Mc.Settlement.Service.ContractModel;
using Mc.Settlement.Service.HostWeb.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Settlement.Service.HostWeb.Filters
{
    /// <summary>
    /// 异常处理拦截器，让页面可以直接将异常暴露出来
    /// 全局异常处理的filter，这个方法要比tracinglog要高，要不然记完tracing之后整形错误
    /// </summary>
    public class SettlementExceptionFilterAttribute : ActionFilterAttribute
    {

        static LogUtil _log = new LogUtil(nameof(SettlementExceptionFilterAttribute));
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {
                SettlementResponse<object> response = new SettlementResponse<object>();
                if (context.Exception is Raven.Rpc.HttpProtocol.Exceptions.InvokeTimeoutException)
                {
                    response = SettlementResponse<object>.Error((int)SettlementCode.TimeOut, SettlementCode.TimeOut.GetDesc());
                }
                else//正常exception
                {
                    //这边可以记录错误原因
                    try
                    {
                        //获取异常类型
                        var exceptionTypeStr = context.Exception.GetType().ToString();
                        string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                        _log.Error(context.Exception, "全局未捕捉的异常,SettlementTraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : "") + ",异常类型:" + exceptionTypeStr);
                    }
                    catch (System.Exception) { }

                    response = SettlementResponse<object>.Error(-1, context.Exception.Message);
                }
                context.Result = new OkObjectResult(response);
                context.Exception = null;
                context.ExceptionHandled = true;//异常已处理
            }
        }
    }
}
