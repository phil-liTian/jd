using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Business.Http
{
    public static class HttpHelper
    {
        public static string GetServerPath(string path)
        {
            return GlobalAppContext.ServiceProvider.GetRequiredService<IWebHostEnvironment>().WebRootPath+path;
        }
    }
}
