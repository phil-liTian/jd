using Mallcoo.LiteApp.API.Client;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
#if DEBUG
            //解决接口调用异常  请求被中止: 未能创建 SSL/TLS 安全通道。
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
#endif
            //UserCenterService
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            //rpcClient_UserCenterService.RegistTracing();
            ClientUser.Client.APIClient.Init(rpcClient_UserCenterService);

            var rpcClient_UserService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);


            var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MallService"]);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);

            //开放平台
            string opServiceUrl = WebConfig.SiteDomain_OpService;
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            Mc.OPService.Client.APIClient.Init(opService);

            //支付中心
            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            //rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //积分换礼
            string giftUrl = ConfigurationManager.AppSettings["Gift_API"];
            var rpcClient_Gift_API = new Raven.Rpc.HttpProtocol.RpcHttpClient(giftUrl);
            Mc.Gift.Client.APIClient.Init(rpcClient_Gift_API);

            //满赠
            string incentiveService = ConfigurationManager.AppSettings["IncentiveService"];
            var rpcClient_IncentiveService = new Raven.Rpc.HttpProtocol.RpcHttpClient(incentiveService);
            Mc.Incentive.Service.Client.APIClient.Init(rpcClient_IncentiveService);

            //3rd
            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            //thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            MallCardOutSideHelper.Init(thirdMallcardClient);

            //var biApi = ConfigurationManager.AppSettings["BI_API"];
            //var biOpenApi = ConfigurationManager.AppSettings["BI_OpenAPI"];
            var customApi = ConfigurationManager.AppSettings["Custom_API"];
            Mc.Custom.BIAPIClient.APIClient.Init(
                ConfigurationManager.AppSettings["BI_OpenAPI"],
                environmentType: WebConfig.IsPublished ? 2 : 0,
                new Raven.Rpc.HttpProtocol.RpcHttpClient(customApi, timeout: 3000)
                );
            Mc.Custom.BIAPIClient.Extension.NewtonsoftJsonRegister(Mc.Custom.BIAPIClient.APIClient.GetInstance, jsonSerializerSettings =>
            {
                jsonSerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
            });

            // 付费会员
            var prcClient_vipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MemberPro_API"]);
            Mc.MemberPro.Service.Client.APIClient.Init(prcClient_vipService);

            //团购
            var rpcClient_TuanService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["TuanUrl"]);
            //rpcClient_TuanService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Tuan.Service.Client.APIClient.Init(rpcClient_TuanService);


            //优惠活动
            var rpcClient_HuiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["HuiUrl"]);
            //rpcClient_HuiService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Promotion.Service.Client.APIClient.Init(rpcClient_HuiService);

            Mc.Custom.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Custom_API_Address));

            ////内容管理
            //Mc.Content.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["ContentService"]));
            // 游戏
            string lotteryServiceUrl = ConfigurationManager.AppSettings["LotteryServiceUrl"];
            var lotteryServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryServiceUrl);
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            var rpcClient_serviceMarket = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_ServiceMarket);
            Mc.AppStore.Client.APIClient.Init(rpcClient_serviceMarket);

            var rpcClient_serviceConsume = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_serviceConsume);
            //开放平台
            var OpenServiceUrl = ConfigurationManager.AppSettings["OpenService_Url"];
            var rpcClient_serviceOpen = new Raven.Rpc.HttpProtocol.RpcHttpClient(OpenServiceUrl);
            Mc.OpenPlatform.Service.Client.APIClient.Init(rpcClient_serviceOpen);
            // 开放平台定制

            Mc.Custom.OpenPlatformClient.APIClient.Init(rpcClient_serviceOpen);

            //消息中心
            var msgClient_Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MessageCenterService"]);
            Mc.MessageCenter.Client.TemplateMessageService.Init(msgClient_Service);
            //联登
            var IAuthFWUrl = ConfigurationManager.AppSettings["IAuthFW_Url"];
            var rpcClient_serviceIAuth = new Raven.Rpc.HttpProtocol.RpcHttpClient(IAuthFWUrl);
            MC.MPUser.IAuth.Client.APIClient.Init(rpcClient_serviceIAuth);
            //LiteAppServiceClient.Init
            //直播间
            var liteAppService_Url = ConfigurationManager.AppSettings["LiteAppService_Url"];
            var liteAppService = new Raven.Rpc.HttpProtocol.RpcHttpClient(liteAppService_Url);
            LiteAppServiceClient.Init(liteAppService);

            //停车场优惠核心
            var parkDiscount_Service = ConfigurationManager.AppSettings["ParkDiscount_Service"];
            var parkDiscount = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkDiscount_Service);
            Mc.Park.DiscountService.Client.ServiceClient.Init(parkDiscount);


            var pmsClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["PMS_Service"]);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);


            //消息中心2.0
            string MessageCenterV2ServiceUrl = ConfigurationManager.AppSettings["MessageCenterV2Service"];
            Mc.MessageCenter2.Client.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MessageCenterV2ServiceUrl));


            int db = 0;
            var dbStr = System.Configuration.ConfigurationManager.AppSettings["Cache_ClientUser_DB"];
            if (!string.IsNullOrWhiteSpace(dbStr))
            {
                db = int.Parse(dbStr);
            }
            Business.RedisServiceClient.Init(ConfigurationManager.AppSettings["Cache_Custom"], db);
            Mallcoo.Fun.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["FunService"]));
            Mc.Custom.WeiXin.McOpenApi.Init();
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