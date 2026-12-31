using Raven.Rpc.HttpProtocol;
using ShoppingMall.Service.Core;

namespace ShoppingMall.Service.HostCore
{
    public static class ServiceConfig
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
            #region 用户中心服务
            //初始化用户中心服务
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 30000);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);
            #endregion

            #region 唯一码服务
            var rpcClient_UniqueCode = new RpcHttpClient(WebConfig.SiteDomain_UniqueCodeService);
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(rpcClient_UniqueCode);
            #endregion

            #region 支付中心
            var rpcClient_PayCenter = new RpcHttpClient(WebConfig.Service_PayCenter, timeout: 10000);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenter);
            #endregion

            #region 卡券
            var rpcClient_Coupon = new RpcHttpClient(WebConfig.Service_Coupon);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_Coupon);
            #endregion

            #region MallService
            var rpcClient_MallService = new RpcHttpClient(WebConfig.Service_Mall);

            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);
            #endregion

            #region 小程序接口服务
            var rpcClient_LiteApp = new RpcHttpClient(WebConfig.LiteApp_Service);
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(rpcClient_LiteApp);
            #endregion


            #region 3rd
            Mc.MallCardHelper.MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));
            #endregion

            return services;
        }
    }
}
