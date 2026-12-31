using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


namespace Mallcoo.LiteApp.API.HostCore.Filters
{
    /// <summary>
    /// 异常捕捉
    /// </summary>
    public class ExceptionFilterAttibute : ActionFilterAttribute
    {
        static Log _log = new Log(nameof(ExceptionFilterAttibute));

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            APIResponse<object> response = new APIResponse<object>();
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {

                if (context.Exception is McException)
                {
                    var mcException = context.Exception as McException;
                    response = APIResponse<object>.Error(mcException.Code, mcException.Message);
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

                    response = APIResponse<object>.Error(Code.ApiReponseCode.Error, context.Exception.Message);
                }
                context.Result = new OkObjectResult(response);
                context.Exception = null;
                context.ExceptionHandled = true;//异常已处理
            }
        }
    }
}
