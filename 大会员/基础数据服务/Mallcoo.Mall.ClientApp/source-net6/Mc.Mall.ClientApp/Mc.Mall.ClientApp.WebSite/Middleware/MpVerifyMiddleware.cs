namespace Mc.Mall.ClientApp.WebSite.Middleware
{
    /// <summary>
    /// 将Framework IHttpHandler 升级为 AspNetCore Middleware。
    /// </summary>
    public class MpVerifyMiddleware
    {
        private RequestDelegate _next;
        public MpVerifyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var id = context.Request.RouteValues["id"]?.ToString();
            context.Response.ContentType = "html/text";
            await context.Response.WriteAsync(id);
        }
    }
}
