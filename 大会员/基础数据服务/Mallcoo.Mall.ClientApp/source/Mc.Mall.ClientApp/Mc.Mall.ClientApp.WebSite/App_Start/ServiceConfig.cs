using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Mall.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var carkVoucherClient = new RpcHttpClient(WebConfig.ProtocolFormat(WebConfig.SiteDomain_Coupon_Service));
            carkVoucherClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            //初始化杨江军卡券系统接口
            CardVoucher.Service.Client.APIClient.Init(carkVoucherClient);

            var userClient = new RpcHttpClient(WebConfig.ProtocolFormat(WebConfig.SiteDomain_ClientUser_Service));
           userClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            //初始化屈博用户中心接口
            Mc.ClientUser.Service.Client.APIClient.Init(userClient);

            //初始化OPService的接口服务
            var rpcClient_OPService = new RpcHttpClient(WebConfig.Service_OPService);
            rpcClient_OPService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //初始化标准版商场基础信息服务
            var mallServiceClient = new RpcHttpClient(WebConfig.Service_MallService);
            mallServiceClient.RegistTracing();
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //初始卡券2.0信息服务
            var couponServiceClient = new RpcHttpClient(WebConfig.SiteDomain_Coupon_Service_v2);
            couponServiceClient.RegistTracing();
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(couponServiceClient);

            //初始化抽奖接口客户端
            var lotteryServiceClient = new RpcHttpClient(WebConfig.Service_LotteryService);
            lotteryServiceClient.RegistTracing();
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);
            
            #region 初始化电影接口服务
            //var movieClient = new RpcHttpClient(WebConfig.ProtocolFormat(WebConfig.SiteDomain_Movie_API));
            //movieClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, Mc.Mobile.WebSite.Util.BasicWebConfig.EnvironmentType);
            //Mc.Movie.Client.APIClient.Init(movieClient);
            #endregion
        }
    }
}
