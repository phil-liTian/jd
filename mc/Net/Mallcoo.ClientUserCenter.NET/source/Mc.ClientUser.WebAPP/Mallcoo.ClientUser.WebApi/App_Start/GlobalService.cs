using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing;
using ConfigurationManager = System.Configuration.ConfigurationManager;
using Mc.ClientUser.API.HostCore.Controllers;

namespace Mc.ClientUser.API.HostCore
{
    public static class GlobalService
    {
        public static void InitGlobalService(this IServiceCollection services)
        {
            //初始化CommonService
            services.AddHttpClient<ServiceController, ServiceController>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(ConfigurationManager.AppSettings["CommonService"]);
            });
            services.AddHttpClient("CommonService", httpClient =>
            {
                httpClient.BaseAddress = new Uri(ConfigurationManager.AppSettings["CommonService"]);
            });
        }
    }
}
