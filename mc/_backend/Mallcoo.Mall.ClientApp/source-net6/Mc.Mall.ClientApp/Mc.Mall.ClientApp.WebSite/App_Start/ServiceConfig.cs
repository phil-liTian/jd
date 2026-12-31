using Mc.Mall.ClientApp.WebSite.Controllers;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Mall.ClientApp.WebSite
{
    public static class ServiceConfig
    {
        public static void InitClient(this IServiceCollection services)
        {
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
            mallServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);
           

            //初始卡券2.0信息服务
            var couponServiceClient = new RpcHttpClient(WebConfig.SiteDomain_Coupon_Service_v2);
            couponServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponServiceClient);

            //初始化抽奖接口客户端
            var lotteryServiceClient = new RpcHttpClient(WebConfig.Service_LotteryService);
            lotteryServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            //初始化CommonService
            services.AddHttpClient<ServiceController,ServiceController>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(WebConfig.Common_Service);
            });
            services.AddHttpClient("CommonService", httpClient =>
            {
                httpClient.BaseAddress = new Uri(WebConfig.Common_Service);
            });
        }
    }
}
