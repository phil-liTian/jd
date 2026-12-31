using Mallcoo.Extensions.Hosting.Middlewares;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Protocol;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Mc.PayCenter.ServerHost.Filters
{
    public class ExceptionHandlingMiddleware
    {
        private readonly ILogger<CustomerExceptionMiddleware> _logger;


        /// <summary>
        /// 委托
        /// </summary>
        private readonly RequestDelegate _next;

        public ExceptionHandlingMiddleware(ILogger<CustomerExceptionMiddleware> logger, RequestDelegate next)
        {
            _logger = logger;
            _next = next;
        }


        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                //要么在中间件中处理，要么被传递到下一个中间件中去
                await _next(context);
            }
            catch (System.Exception ex)
            {
                // 捕获异常
                await HandleExceptionAsync(context, ex); 
            }
        }

        /// <summary>
        /// 处理异常
        /// </summary>
        /// <param name="context"></param>
        /// <param name="exception"></param>
        /// <returns></returns>
        private async Task HandleExceptionAsync(HttpContext context, System.Exception exception)
        {
            context.Response.ContentType = "application/json";  // 返回json 类型
            var response = context.Response;
            Protocol.PayResponse<object> returnResult = new PayResponse<object>();
            if (exception is McPayException)
            {
                var mcPayException = exception as McPayException;
                returnResult = Protocol.PayResponse<object>.Error(mcPayException.Code, mcPayException.Msg);
            }
            else//正常exception
            {
                //这边可以记录错误原因
                try
                {
                    string traceId = Raven.Rpc.Tracing.Helpers.TracingHelper.TraceId;
                    _logger.LogError(exception, "全局未捕捉的异常,TraceId:" + (!string.IsNullOrEmpty(traceId) ? traceId : ""));
                }
                catch (System.Exception) { }

                returnResult = Protocol.PayResponse<object>.Error(-1, exception.Message);
            }
            string result = JsonConvert.SerializeObject(returnResult);
            await context.Response.WriteAsync(result);
        }
    }
}
