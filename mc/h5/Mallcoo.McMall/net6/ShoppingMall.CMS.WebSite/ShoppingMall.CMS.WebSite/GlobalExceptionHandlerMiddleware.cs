using Newtonsoft.Json;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Inventory.Helper;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Infrastructure;
using System.Net;

namespace ShoppingMall.CMS.WebSite
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // 记录异常日志
                _logger.LogError(ex, "全局捕获异常: {Message}", ex.Message);

                // 处理并返回错误响应
                await HandleExceptionAsync(context, ex);
            }
        }
       
        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // 默认状态码
            var statusCode = HttpStatusCode.OK;
            // 设置响应内容格式
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            // 构建错误响应对象
            var errorResponse = new Result
            {
                Code = CodeEnum.Error,
                Message = "服务器异常:" + ex.Message,
                Exception = ex
            };

            // 序列化并返回
            var json = JsonConvert.SerializeObject(errorResponse);
            await context.Response.WriteAsync(json);
        }
    }
}
