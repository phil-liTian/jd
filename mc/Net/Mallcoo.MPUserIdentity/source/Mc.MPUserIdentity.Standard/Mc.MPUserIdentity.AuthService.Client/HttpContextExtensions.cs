using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.MPUserIdentity.AuthService.Client
{
    /// <summary>
    /// 
    /// </summary>
    public static class HttpContextExtensions
    {
        public static IApplicationBuilder UseStaticHttpContext(this IApplicationBuilder app)
        {
            var httpContextAccessor = app.ApplicationServices.GetRequiredService<IHttpContextAccessor>();

            HttpContextData.Configure(httpContextAccessor);
            WebSiteAuth.Configure(httpContextAccessor);

            return app;
        }
    }
}
