using Raven.Rpc.HttpProtocol;
using ShoppingMall.Open.ExpressService.HostWeb.Core;

namespace ShoppingMall.Open.Service.HostWeb
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services) {
            var rpcClient_PayCenter = new RpcHttpClient(WebConfig.Service_PayCenter);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenter);

            var rpcClient_LiteApp = new RpcHttpClient(WebConfig.LiteApp_Service);
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(rpcClient_LiteApp);
            return services;
        }
    }
}
