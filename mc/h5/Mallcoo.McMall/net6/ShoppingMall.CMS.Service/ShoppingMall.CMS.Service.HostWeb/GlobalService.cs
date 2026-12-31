using Mc.HF.Staging.Client.Factories;
using Mc.MallCardHelper;
using Raven.Rpc.HttpProtocol;
using ShoppingMall.CMS.Service.HostWeb.Core;

namespace ShoppingMall.CMS.Service.HostWeb
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services) {
            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new RpcHttpClient(ShoppingMall.CMS.Service.HostWeb.Core.WebConfig.SiteDomain_CMSAuthService));
            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(ShoppingMall.CMS.Service.HostWeb.Core.WebConfig.Service_User));

            //支付中心
            Mc.PayCenter.Client.PayService.Init(new RpcHttpClient(Core.WebConfig.Service_PayCenter));

            //mall service
            Mc.Mall.Client.APIClient.Init(new RpcHttpClient(Core.WebConfig.Service_Mall));

            //券中心
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Core.WebConfig.Service_Coupon2));

            #region 优惠核心
            Mc.Park.DiscountService.Client.ServiceClient.Init(new RpcHttpClient(Core.WebConfig.PromotionServiceUrl));
            #endregion 

            #region 电商内网shopping.service服务

            ShoppingMall.Service.Client.APIClient.Init(new RpcHttpClient(Core.WebConfig.ShoppingServiceUrl));

            #endregion

            //唯一码服务
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(new RpcHttpClient(Core.WebConfig.UniqueCodeService));

            //3rd
            MallCardOutSideHelper.Init(new RpcHttpClient(""));

            //初始化hangfire
            //StagingServiceFactory.Init(Core.WebConfig.TSPAppID);


            //销控
            var pmsClient = new RpcHttpClient(Core.WebConfig.PMS_Service);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);


            //付费会员
            Mc.MemberPro.Service.Client.APIClient.Init(new RpcHttpClient(Core.WebConfig.Service_Vip));

            //liteapp
            var liteappRpcClient = new RpcHttpClient(Core.WebConfig.Service_Liteapp);
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(liteappRpcClient);

            //新商场服务接口
            Mc.MallService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.MC_MallService));


            return services;
        }
    }
}
