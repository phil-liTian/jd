using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using ShoppingMall.Mobile.WebSite.Core;

namespace ShoppingMallcoo.Mobile.WebSite
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
            // 在应用程序启动时运行的代码

            //opService
            var opServiceRPCClient = new RpcHttpClient(WebConfig.OpServiceUrl);
            opServiceRPCClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, BasicWebConfig.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(new RpcHttpClient(WebConfig.OpServiceUrl));

            return services;
        }
    }
}
