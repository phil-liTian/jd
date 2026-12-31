using Mallcoo.LiteApp.Business;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Web;

namespace Mallcoo.LiteApp.MP.Filters
{

    public class LiteAppPageExceptionAttribute : ExceptionFilterAttribute
    {
        static Log _log = new Log(nameof(LiteAppPageExceptionAttribute));

        public override async Task OnExceptionAsync(ExceptionContext actionExecutedContext)
        {

            if (!actionExecutedContext.ExceptionHandled)//如果异常没有处理
            {
                if (actionExecutedContext.Exception != null)
                {
                    var code = (actionExecutedContext.Exception as HttpException)?.GetHttpCode();
                    if (code == (int)HttpStatusCode.NotFound)
                    {
                        actionExecutedContext.Result = new RedirectResult("~/ErrPage/404.html");
                    }
                    else
                    {
                        actionExecutedContext.Result = new RedirectResult("~/ErrPage/500.html");
                    }
                    //这边可以记录错误原因
                    try
                    {
                        string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                        _log.Error(actionExecutedContext.Exception, "全局未捕捉的异常,TraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : ""));
                    }
                    catch (System.Exception) { }

                    actionExecutedContext.ExceptionHandled = true;//异常已处理
                }
            }
            await base.OnExceptionAsync(actionExecutedContext);
        }
    }
}