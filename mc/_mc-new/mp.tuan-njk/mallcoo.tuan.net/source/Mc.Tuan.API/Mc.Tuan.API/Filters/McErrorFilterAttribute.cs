using Mc.CouponCenter.Enum;
using Mc.Tuan.API.ContractModel;
using Mc.Tuan.Code;
using Mc.Tuan.Entity;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.Tuan.API.Filters
{
    /// <summary>
    /// 异常处理拦截器，让页面可以直接将异常暴露出来
    /// 全局异常处理的filter，这个方法要比tracinglog要高，要不然记完tracing之后整形错误
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class McErrorFilterAttribute : ActionFilterAttribute
    {
        static Log _log = new Log(nameof(McErrorFilterAttribute));

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            ResponseModel<object> response = new ResponseModel<object>();
            if (context != null && context.Exception != null && !context.ExceptionHandled)//如果异常没有处理
            {
                if (context.Exception is McTuanException)
                {
                    var mcTuanException = context.Exception as McTuanException;
                    response = new ResponseModel<object>()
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

                    //这边可以记录错误原因
                    try
                    {
                        if (context.Exception.GetType().FullName == "MongoDB.Driver.MongoAuthenticationException" || context.Exception.GetType().FullName == "MongoDB.Driver.MongoConfigurationException" || context.Exception.Source== "MongoDB.Driver.Core")
                        {
                            response = new ResponseModel<object>()
                            {
                                Code = (int)APIResponseCode.GroupDBError,
                                Message = APIResponseCode.GroupDBError.Description()
                            };
                        }
                        else if(context.Exception.GetType().FullName == "Mc.Mobile.API.Util.Exceptions.UserTokenErrorException")
                        {
                            response = new ResponseModel<object>()
                            {
                                Code = 320,
                                Message = "用户Token不存在"
                            };
                        }
                        else
                        {
                            response = new ResponseModel<object>()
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
