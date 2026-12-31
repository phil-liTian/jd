using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace   Mc.PayCenter.Util
{
    public static class ServerPathUtil
    {
        public static string GetServerPath(string path)
        {
            return GlobalAppContext.ServiceProvider.GetRequiredService<IWebHostEnvironment>().WebRootPath + path;
        }

        public static string GetContentRootPath(string path)
        {
            return GlobalAppContext.ServiceProvider.GetRequiredService<IWebHostEnvironment>().ContentRootPath + path;
        }
    }
}
