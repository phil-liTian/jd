using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Mall.ClientApp.WebSite.App_Start
{
    public static class ServiceConfig
    {
        public static void InitClient(this IServiceCollection services)
        {
           /* var carkVoucherClient = new RpcHttpClient(WebConfig.ProtocolFormat(WebConfig.SiteDomain_Coupon_Service));
            carkVoucherClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            //初始化卡券系统接口
            CardVoucher.Service.Client.APIClient.Init(carkVoucherClient);*/

            var userClient = new RpcHttpClient(WebConfig.ProtocolFormat(WebConfig.SiteDomain_ClientUser_Service));
            userClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            //初始化用户中心接口
            Mc.ClientUser.Service.Client.APIClient.Init(userClient);

            //初始化OPService的接口服务
            var rpcClient_OPService = new RpcHttpClient(WebConfig.Service_OPService);
            rpcClient_OPService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //初始化标准版商场基础信息服务
            var mallServiceClient = new RpcHttpClient(WebConfig.Service_MallService);
            mallServiceClient.RegistTracing();
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

        }
    }
}
