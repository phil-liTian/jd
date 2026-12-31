using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.MallCardHelper;
using Mc.Custom.ClientApp.Service;

namespace Mc.Custom.ClientApp.API.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //UserCenterService
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            var rpcClient_ConsumService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            rpcClient_ConsumService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumService);



            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            MallCardOutSideHelper.Init(thirdMallcardClient);


            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            rpcClient_CardVoucherService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //支付中心
            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //激励
            string incentiveUrl = ConfigurationManager.AppSettings["IncentiveUrl"];
            var rpcClient_incentiveService = new Raven.Rpc.HttpProtocol.RpcHttpClient(incentiveUrl);
            rpcClient_incentiveService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Incentive.Service.Client.APIClient.Init(rpcClient_incentiveService);

            var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomUrl"]);
            rpcClient_CustomService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Client.APIClient.Init(rpcClient_CustomService);

            // 第三方优惠券服务 CouponThirdUrl
            var rpcClient_CouponThirdService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CouponThirdUrl"]);
            rpcClient_CouponThirdService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            CouponThird.API.Client.CouponThirdAPIClient.Init(rpcClient_CouponThirdService);

            //团购
            var rpcClient_TuanService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["TuanUrl"]);
            rpcClient_TuanService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Tuan.Service.Client.APIClient.Init(rpcClient_TuanService);


            //优惠活动
            var rpcClient_HuiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["HuiUrl"]);
            rpcClient_HuiService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Promotion.Service.Client.APIClient.Init(rpcClient_HuiService);


            //礼品
            var rpcClient_GiftService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["GiftUrl"]);
            rpcClient_GiftService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Gift.Client.APIClient.Init(rpcClient_GiftService);

            //微信
            string opServiceUrl = System.Configuration.ConfigurationManager.AppSettings["OpService"];
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            opService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(opService);

            string McOpenApiUrl = ConfigurationManager.AppSettings["OpenAPI"];
            //var mcOpenApi = new Raven.Rpc.HttpProtocol.RpcHttpClient((opServiceUrl), timeout: 60000);
            //mcOpenApi.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Custom.WeiXin.McOpenApi.Init(McOpenApiUrl);

            // 游戏
            //抽奖服务 lottery.service.mallcoo.cn 已下线，RPC 初始化注释
            //string lotteryServiceUrl = ConfigurationManager.AppSettings["LotteryServiceUrl"];
            //var lotteryServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryServiceUrl);
            //Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            // 商城服务
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));

            // 停车服务 SiteDomain_Park_API
            Mc.Park.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["SiteDomain_Park_API"]));

            // 付费会员
            var prcClient_vipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["VIP_API"]);
            prcClient_vipService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MemberPro.Service.Client.APIClient.Init(prcClient_vipService);
        }

        private static void RpcClient_UserCenterService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}
