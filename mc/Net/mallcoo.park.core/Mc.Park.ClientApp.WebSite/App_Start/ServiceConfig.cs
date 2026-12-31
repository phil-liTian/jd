using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
namespace Mc.Park.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var rpcClient_ParkService = new RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_Park_API), timeout: 20000);
            Client.APIClient.Init(rpcClient_ParkService);
            Client.APIClient.GetInstance.RegisterTokenFunc(() => 
            {
                return HttpContextData.Token;
            });

            //ApiService
            var rpcClient_ApiService = new RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_API), timeout: 20000);
            rpcClient_ApiService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Util.McApi.Init(rpcClient_ApiService);

            //用户中心初始化
            var rpcClient_user = new RpcHttpClient(WebConfig.Service_UserCenter, timeout: 20000);
            rpcClient_user.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            ClientUser.Service.Client.APIClient.Init(rpcClient_user);

        }
    }
}