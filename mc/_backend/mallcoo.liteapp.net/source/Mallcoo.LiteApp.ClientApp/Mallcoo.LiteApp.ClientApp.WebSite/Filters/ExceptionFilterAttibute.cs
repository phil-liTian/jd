using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Mallcoo.LiteApp.ClientApp.WebSite.Models;
using Mc.Mall.Code;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Filters
{
    /// <summary>
    /// 异常捕捉
    /// </summary>
    public class ExceptionFilterAttibute : ActionFilterAttribute
    {
        static Log _log = new Log(nameof(ExceptionFilterAttibute));

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            ResponseModel<object> response = new ResponseModel<object>();
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {

                if (context.Exception is McException)
                {
                    var mcException = context.Exception as McException;
                    response = ResponseModel<object>.Error(mcException.Code.GetValue(), mcException.Message);
                    context.Result = new OkObjectResult(response);
                }
                else if (context.Exception is UserRiskControlException)
                {
                    var mcException = context.Exception as UserRiskControlException;
                    response = ResponseModel<object>.Error(mcException.Code.GetValue(), mcException.Message, mcException.UserRiskControlData);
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

                    response = ResponseModel<object>.Error(Code.ApiReponseCode.Error.GetValue(), context.Exception.Message);
                }
                context.Result = new OkObjectResult(response);
                context.Exception = null;
                context.ExceptionHandled = true;//异常已处理
            }
        }
    }
}
