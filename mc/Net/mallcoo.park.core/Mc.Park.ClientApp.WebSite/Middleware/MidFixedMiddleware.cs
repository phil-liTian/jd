using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System.Collections.Specialized;

namespace Mc.Park.ClientApp.WebSite.Middleware
{
    /// <summary>
    /// 将Framework IHttpHandler 升级为 AspNetCore Middleware。
    /// </summary>
    public class MidFixedMiddleware
    {
        private RequestDelegate _next;
        public MidFixedMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var queryStr = context.Request.QueryString;
            if (queryStr.HasValue)
            {
                var originalQueryString = context.Request.QueryString.Value;
                originalQueryString = originalQueryString.Replace("mid", "_midOld");
                // 构建新的请求 URI
                var prefix = WebConfig.SiteDomain_Park_WebSite.ToLower();
                var newRequestUri = $"{prefix}{(!string.IsNullOrWhiteSpace(context.Request.Path.Value) ? context.Request.Path.Value.TrimStart('/') : "")}{originalQueryString}";
                context.Response.Redirect(newRequestUri);
            }
            else
            {
                await _next(context);
            }
        }
    }
}
