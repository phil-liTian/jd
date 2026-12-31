using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.AliPay;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.TaskService.WebApi.Filters
{
    /// <summary>
    /// 异常处理拦截器，让页面可以直接将异常暴露出来
    /// 全局异常处理的filter，这个方法要比tracinglog要高，要不然记完tracing之后整形错误
    /// </summary>
    public class McExceptionFilterAttribute : ActionFilterAttribute
    {
        static Log _log = new Log(nameof(McExceptionFilterAttribute));

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {
                Protocol.PayResponse<object> response = new PayResponse<object>();
                if (context.Exception is McPayException)
                {
                    var mcPayException = context.Exception as McPayException;
                    response = Protocol.PayResponse<object>.Error(mcPayException.Code, mcPayException.Msg);
                    context.Result = new OkObjectResult(response);
                }

                else if (context.Exception is Raven.Rpc.HttpProtocol.Exceptions.InvokeTimeoutException)
                {
                    response = Protocol.PayResponse<object>.Error((int)ResponseCode.TimeOut, ResponseCode.TimeOut.Description());
                }
                else if (context.Exception is AliPayException)
                {
                    response = Protocol.PayResponse<object>.Error((int)ResponseCode.AliPayPayFail, context.Exception.Message);
                }
                else if (context.Exception is TimeoutException)
                {
                    response = Protocol.PayResponse<object>.Error((int)ResponseCode.ExternalTimeOut, ResponseCode.ExternalTimeOut.Description());
                }
                else if (context.Exception is McPayMpException)
                {
                    response = Protocol.PayResponse<object>.Error((int)ResponseCode.ChannelServiceError, context.Exception.Message);
                }
                else//正常exception
                {
                    //这边可以记录错误原因
                    try
                    {
                        //获取异常类型
                        var exceptionTypeStr = context.Exception.GetType().ToString();
                        string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                        _log.Error(context.Exception, "全局未捕捉的异常,PayTraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : "") + ",异常类型:" + exceptionTypeStr);
                    }
                    catch (System.Exception) { }

                    response = Protocol.PayResponse<object>.Error(-1, context.Exception.Message);
                }
                context.Result = new OkObjectResult(response);
                context.Exception = null;
                context.ExceptionHandled = true;//异常已处理
            }
        }
    }
}
