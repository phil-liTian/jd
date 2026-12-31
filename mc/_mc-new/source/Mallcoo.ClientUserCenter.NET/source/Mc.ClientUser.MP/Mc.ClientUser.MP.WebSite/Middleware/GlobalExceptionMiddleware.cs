using Mc.ClientUser.MP.WebSite.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using System;

namespace Mc.ClientUser.MP.WebSite.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionMiddleware(RequestDelegate next, IHostEnvironment environment)
        {
            _next = next;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (System.Exception ex)
            {
                // 记录异常堆栈信息到日志
                Console.WriteLine($"GlobalExceptionMiddleware捕获异常: {ex.Message}");
                Console.WriteLine($"堆栈跟踪: {ex.StackTrace}");
                
                if (_environment.IsDevelopment())
                {
                    // 开发环境：直接抛出异常，方便排查问题
                    throw;
                }
                else
                {
                    // 正式环境：跳转到500错误页面
                    var result = CommonBLL.Goto500Error();
                    
                    // 设置响应状态码为500
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    
                    // 如果是RedirectResult，执行重定向
                    if (result is RedirectResult redirectResult)
                    {
                        context.Response.Redirect(redirectResult.Url);
                        return;
                    }
                }
            }
        }
    }
}