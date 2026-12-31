using Mc.MPUserIdentity.AuthService.Client;
using Mc.OpenPlatform.MP.Repository.Log;
using Mc.OpenPlatform.MP.WebSite.Core;
using Raven.Rpc.HttpProtocol.Tracing;
using System.IO;

namespace Mc.OpenPlatform.MP.WebSite.App_Start
{
    public class ServiceConfig
    {
        public static void Init()
        {
  

            //初始化【配置系统接口】
            WebConfig.Init();

            //初始化【授权登陆】
            var authClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.MPAuth_Service);
            authClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            AuthAPIClient.Init(authClient);

            //初始化【标准版商场基础信息服务】
            var mallServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Mall);
            mallServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString()); 
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //初始化【卡券系统2.0接口】
            var coupon_rpc2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Coupon2,timeout:40000);   
            coupon_rpc2.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(coupon_rpc2);
        }
    }
}
