using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Park.ClientApp.WebSite.Middleware
{
    /// <summary>
    /// 将Framework IHttpHandler 升级为 AspNetCore Middleware。
    /// </summary>
    public class UndLineFixedMiddleware
    {
        private RequestDelegate _next;
        public UndLineFixedMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var originalPath = context.Request.Path.Value;
            if (originalPath != null && originalPath.Contains("_"))
            {
                string newPath = originalPath.Replace("_", "/").TrimStart('/');
                var originalQueryString = context.Request.QueryString.Value;
                // 构建新的请求 URI
                var prefix = WebConfig.SiteDomain_Park_WebSite.ToLower();
                var newRequestUri = $"{prefix}{newPath}{originalQueryString}";
                context.Response.Redirect(newRequestUri);
            }
            else
            {
                await _next(context);
            }
            
        }
    }
}
