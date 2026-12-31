using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;

namespace Mc.Content.ClientApp.WebSite
{
    public class CustomStaticFileMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly StaticFileMiddleware _staticFileMiddleware;

        public CustomStaticFileMiddleware(RequestDelegate next, IWebHostEnvironment hostingEnv, IOptions<StaticFileOptions> options, ILoggerFactory loggerFactory)
        {
            _next = next;

            // 通过调整请求路径来忽略大小写
            var fileOptions = options.Value;
            fileOptions.OnPrepareResponse = ctx =>
            {
                ctx.Context.Request.Path = ctx.Context.Request.Path.Value.ToLowerInvariant();
            };

            _staticFileMiddleware = new StaticFileMiddleware(next, hostingEnv, Options.Create(fileOptions), loggerFactory);
        }

        public async Task Invoke(HttpContext context)
        {
            await _staticFileMiddleware.Invoke(context);
        }
    }


}
