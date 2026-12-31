using Mc.Mall.Enum;
using Mc.Tuan.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.Service.Host.Filters
{
    /// <summary>
    /// 异常处理拦截器，让页面可以直接将异常暴露出来
    /// 全局异常处理的filter，这个方法要比tracinglog要高，要不然记完tracing之后整形错误
    /// </summary>
    public class McErrorFilterAttribute : ActionFilterAttribute
    {
        static Log _log = new Log(nameof(McErrorFilterAttribute));

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            ResponseModel<object, int> response = new ResponseModel<object, int>();
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {
                if (context.Exception is McTuanException)
                {
                    var mcTuanException = context.Exception as McTuanException;
                    response = new ResponseModel<object, int>()
                    {
                        Code = mcTuanException.Code,
                        Message = mcTuanException.Msg
                    };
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

                    response = new ResponseModel<object, int>()
                    {
                        Code = -1,
                        Message = context.Exception.Message
                    };

                    //这边可以记录错误原因
                    try
                    {
                        if (context.Exception.GetType().FullName == "MongoDB.Driver.MongoAuthenticationException" || context.Exception.GetType().FullName == "MongoDB.Driver.MongoConfigurationException" || context.Exception.Source == "MongoDB.Driver.Core")
                        {
                            response = new ResponseModel<object, int>()
                            {
                                Code = (int)APIResponseCode.GroupDBError,
                                Message = APIResponseCode.GroupDBError.Description()
                            };
                        }
                        else
                        {
                            response = new ResponseModel<object, int>()
                            {
                                Code = -1,
                                Message = context.Exception.Message
                            };
                        }
                    }
                    catch (System.Exception) { }

                }
                context.Result = new OkObjectResult(response);
                context.Exception = null;
                context.ExceptionHandled = true;//异常已处理
            }
        }
    }
}
