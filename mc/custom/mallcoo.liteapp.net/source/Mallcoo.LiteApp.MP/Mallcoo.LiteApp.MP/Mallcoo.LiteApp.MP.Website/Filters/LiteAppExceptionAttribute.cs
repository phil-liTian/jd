using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.MP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mallcoo.LiteApp.MP.Filters
{
    public class LiteAppExceptionAttribute : ExceptionFilterAttribute
    {
        static Log _log = new Log(nameof(LiteAppExceptionAttribute));

        public override async Task OnExceptionAsync(ExceptionContext actionExecutedContext)
        {

            if (!actionExecutedContext.ExceptionHandled)//如果异常没有处理
            {
                if (actionExecutedContext.Exception != null)
                {
                    var response = new ResponseModel();
                    var exception = actionExecutedContext.Exception as McException;
                    if (exception != null)
                    {
                        response.Code = (int)exception.Code;
                        response.Message = exception.Code.GetDesc() + ":" + exception.Message;

                        actionExecutedContext.Result = new OkObjectResult(response);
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


                        response.Code = -1;
                        response.Message = actionExecutedContext.Exception.Message + ":" + actionExecutedContext.Exception.StackTrace;
                        actionExecutedContext.Result = new OkObjectResult(response);
                    }

                    actionExecutedContext.ExceptionHandled = true;//异常已处理
                }
            }
            await base.OnExceptionAsync(actionExecutedContext);
        }
    }
}