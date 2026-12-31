using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Enum;
using Mc.PayCenter.MP.Models;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.PayCenter.MP.Filters
{
    /// <summary>
    /// 支付中心全局异常处理
    /// </summary>
    public class PayCenterExceptionAttribute: ExceptionFilterAttribute
    {

        static Log _log = new Log(nameof(PayCenterExceptionAttribute));


        public override async Task OnExceptionAsync(ExceptionContext actionExecutedContext)
        {
            if (!actionExecutedContext.ExceptionHandled)//如果异常没有处理
            {
                if (actionExecutedContext.Exception != null)
                {
                    ResponseModel result = new ResponseModel();

                    //已知异常处理
                    if (actionExecutedContext.Exception is McPayException)
                    {
                        var exception = actionExecutedContext.Exception as McPayException;

                        result.Code = (int)exception.Code;
                        result.Message = "错误码:" + exception.Code + "," + actionExecutedContext.Exception.Message;
                        actionExecutedContext.Result = new OkObjectResult(result);
                    }
                    else
                    {

                        //这边可以记录错误原因
                        try
                        {
                            _log.Error(actionExecutedContext.Exception);
                            string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                            _log.Error(actionExecutedContext.Exception, "全局未捕捉的异常,TraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : ""));
                        }
                        catch (System.Exception) { }

                        //未知异常处理
                        result.Code = (int)ResponseCode.Fail;
                        result.Message = "错误码:" + ResponseCode.Fail + "," + actionExecutedContext.Exception.Message;
                        actionExecutedContext.Result = new OkObjectResult(result);
                    }

                    actionExecutedContext.ExceptionHandled = true;//异常已处理
                }
            }
            await base.OnExceptionAsync(actionExecutedContext);
        }
    }
}