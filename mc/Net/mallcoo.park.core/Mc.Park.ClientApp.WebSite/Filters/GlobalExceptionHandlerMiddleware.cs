using Mc.Mobile.WebSite.Util;
using Newtonsoft.Json;

namespace Mc.Park.ClientApp.WebSite.Filters
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
                var cookies = string.Join("; ", context.Request.Cookies.Keys.Select(x => $"{x}: {context.Request.Cookies[x]}"));
                Mallcoo.Extensions.NLogFactory.Instance.Error($"UseExceptionHandler:{context.Request.Path.ToString()}:{cookies}");

                _logger.LogWarning(ex, "An unhandled exception has occurred.");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // 强制重定向
            var newRequestUri = $"{BasicWebConfig.SiteDomain_Home}500.html";
            context.Response.Redirect(newRequestUri, false);
            await context.Response.CompleteAsync();
        }
    }

    public class ErrorDetails
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
