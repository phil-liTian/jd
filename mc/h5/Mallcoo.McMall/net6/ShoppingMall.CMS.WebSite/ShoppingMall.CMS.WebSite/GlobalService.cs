using Raven.Rpc.HttpProtocol;
using ShoppingMall.CMS.WebSite.Core;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 基础程序服务
    /// </summary>
    public static class GlobalService
    {
        /// <summary>
        /// 相关客户端初始化
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            Core.APIClient.CMSAPIClient.Init(new RpcHttpClient(WebConfig.SiteDomain_CMSService, timeout: 1000000));

            Mc.MallCardHelper.MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));

            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_User));

            Mc.Mall.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_Mall));

            //Mc.MemberPro.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.Service_Vip));

            //销控
            var pmsClient = new RpcHttpClient(WebConfig.PMS_Service);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);

            return services;
        }
    }
}
