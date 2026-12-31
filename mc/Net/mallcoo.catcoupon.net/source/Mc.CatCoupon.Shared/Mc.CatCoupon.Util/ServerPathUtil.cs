using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.Util
{
    public static class ServerPathUtil
    {
        public static string GetServerPath(string path)
        {
            return GlobalAppContext.ServiceProvider.GetRequiredService<IWebHostEnvironment>().WebRootPath + path;
        }
    }
}
