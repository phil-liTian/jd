using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Raven.Rpc.HttpProtocol.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Mc.OpenPlatform.ClientApp.WebApi.Filters
{
    /// <summary>
    /// 全局异常处理
    /// </summary>
    public class ExceptionAttribute : ExceptionFilterAttribute
    {
        /// <summary>
        /// OnException
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        /// <returns></returns>
        public override void OnException(ExceptionContext actionExecutedContext)
        {
            try
            {
                var result = new APIResponse();
                string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}", actionExecutedContext.Exception.GetType().Name, actionExecutedContext.Exception.Message, actionExecutedContext.Exception.TargetSite, actionExecutedContext.Exception.Source);

                if (actionExecutedContext.Exception is InvokeTimeoutException
                    || actionExecutedContext.Exception is TaskCanceledException
                    || actionExecutedContext.Exception is OperationCanceledException)
                {
                    result = ResponseBuilder.Create(ClientCode.Overtime);
                }
                else if (actionExecutedContext.Exception is HttpRequestException)
                {
                    result = ResponseBuilder.Create(ClientCode.Overtime);
                }
                else if (actionExecutedContext.Exception is Newtonsoft.Json.JsonException
                    || actionExecutedContext.Exception is FormatException
                    || actionExecutedContext.Exception is ArgumentNullException)
                {
                    result = ResponseBuilder.Create(ClientCode.ParamsError, message);
                }
                else
                {
                    result = ResponseBuilder.Create(ClientCode.Error, message);
                }

                actionExecutedContext.Result = new JsonResult(result);
            }
            catch (Exception)
            {
                actionExecutedContext.Result = new JsonResult(new APIResponse { Code = (int)ClientCode.Error, Message = "全局异常处理失败" });
            }

            actionExecutedContext.ExceptionHandled = true;

            base.OnException(actionExecutedContext);
        }

        /// <summary>
        /// OnExceptionAsync(异步方法无法拦截，改用同步)
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /*public override async Task OnExceptionAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
        {
            string message = string.Format("消息类型：{0}<br>消息内容：{1}<br>引发异常的方法：{2}<br>引发异常的对象：{3}", actionExecutedContext.Exception.GetType().Name, actionExecutedContext.Exception.Message, actionExecutedContext.Exception.TargetSite, actionExecutedContext.Exception.Source);

            var result = ResponseBuilder.Create(ClientCode.Overtime, message);

            actionExecutedContext.Response = actionExecutedContext.Request.CreateResponse(HttpStatusCode.OK, result, "application/json");

            await base.OnExceptionAsync(actionExecutedContext, cancellationToken);
        }*/

    }
}
