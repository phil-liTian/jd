using Mc.CatCoupon.API.Business;
using Mc.CatCoupon.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.CatCoupon.API.HostCore.Filters
{
    /// <summary>
    /// 异常处理拦截器，让页面可以直接将异常暴露出来
    /// 全局异常处理的filter，这个方法要比tracinglog要高，要不然记完tracing之后整形错误
    /// </summary>
    public class McExceptionFilterAttribute : ActionFilterAttribute
    {

        static Log _log = new Log();

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            ContractModel.APIResponse<object> response;
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {
                if (context.Exception is McException)
                {
                    var mcException = context.Exception as McException;
                    response = ContractModel.APIResponse<object>.Error(mcException.Code, mcException.Message);
                    context.Result = new OkObjectResult(response);
                }
                else//正常exception
                {
                    //这边可以记录错误原因
                    try
                    {
                        string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                        _log.Error(context.Exception, "全局未捕捉的异常,TraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : ""));
                    }
                    catch (System.Exception) { }
                    response = ContractModel.APIResponse<object>.Error(ClientCode.APIClientCode.Unknown, context.Exception.Message);
                    context.Result = new OkObjectResult(response);
                }
                context.Exception = null;
                context.ExceptionHandled = true;//异常已处理
            }
        }
    }
}
