using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.MemberPro.MP.WebSite.Core
{
    public static class ServiceClient
    {
        #region 接口客户端初始化
        /// <summary>
        /// 接口客户端初始化
        /// </summary>
        public static void ServiceClientInit(this IServiceCollection services)
        {
            //授权登陆初始化
            //AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MPAuth));

            //user
            var rpcUser = new RpcHttpClient(WebConfig.Sevice_UserCenter, timeout: 4000);
            rpcUser.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            ClientUser.Service.Client.APIClient.Init(rpcUser);

            //memberplus
            var rpcMemberplus = new RpcHttpClient(WebConfig.Service_VIP, timeout: 4000);
            rpcMemberplus.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.MemberPro.Service.Client.APIClient.Init(rpcMemberplus);

            //mall service
            var rpcMallService = new RpcHttpClient(WebConfig.Service_Mall);
            rpcMallService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Mall.Client.APIClient.Init(rpcMallService);

            //AppStore Plugin  Service_AppStore Site_Plugin
            var rpcAppStoreService = new RpcHttpClient(WebConfig.Service_AppStore);
            rpcAppStoreService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.AppStore.Client.APIClient.Init(rpcAppStoreService);


            //销控服务
            var pmsClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.PMS_Service);
            pmsClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);

            //券中心
            var couponRpc = new RpcHttpClient(WebConfig.Service_Coupon);
            couponRpc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponRpc);

            // 优惠核心
            var discountCoreClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Park_Discount);
            discountCoreClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Park.DiscountService.Client.ServiceClient.Init(discountCoreClient);
        }
        #endregion
    }
}
