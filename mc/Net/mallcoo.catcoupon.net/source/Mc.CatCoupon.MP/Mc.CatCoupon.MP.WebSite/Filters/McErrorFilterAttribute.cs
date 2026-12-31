using Mc.CatCoupon.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Net;
using System.Web;

namespace Mc.CatCoupon.MP.WebSite.Filters
{
    /// <summary>
    /// 异常处理拦截器，让页面可以直接将异常暴露出来
    /// 全局异常处理的filter，这个方法要比tracinglog要高，要不然记完tracing之后整形错误
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class McErrorFilterAttribute : ExceptionFilterAttribute
    {
        static Log _log = new Log();

        public override  async Task OnExceptionAsync(ExceptionContext context)
        {
            if (!context.ExceptionHandled)//如果异常没有处理
            {
                if (context.Exception != null)
                {
                    var code = (context.Exception as HttpException)?.GetHttpCode();
                    if (code == (int)HttpStatusCode.NotFound)
                    {
                        context.Result = new RedirectResult("~/ErrPage/404.html");
                    }
                    else
                    {
                        context.Result = new RedirectResult("~/ErrPage/500.html");
                    }
                    //这边可以记录错误原因
                    try
                    {
                        string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                        _log.Error(context.Exception, "全局未捕捉的异常,TraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : ""));
                    }
                    catch (System.Exception) { }
                    context.ExceptionHandled = true;//异常已处理
                }
            }
             await base.OnExceptionAsync(context);
        }
    }
}
