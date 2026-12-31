using Mc.Incentive.MP.Service.RPCClient;
using Mc.Incentive.MP.WebSite.Core;
using Raven.Rpc.HttpProtocol;

namespace Mc.Incentive.MP.WebSite
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
            //授权登陆初始化
            //AuthAPIClient.Init(new RpcHttpClient(WebConfig.CMSAuthService));
            //用户中心接口初始化
            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_User));
            //卡券2接口初始化
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(WebConfig.Service_Coupon2));
            //抽奖接口V2
            Mallcoo.Fun.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_LotteryV2));
            //满赠接口
            Mc.Incentive.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_Incentive, timeout: 20000));

            //销控
            var pmsClient = new RpcHttpClient(WebConfig.PMS_Service);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);

            return services;
        }
    }
}
