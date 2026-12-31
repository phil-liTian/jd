using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //UserCenterService
            //string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            //var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            //rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            //rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            //rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            ////rpcClient_UserCenterService.RegistTracing();
            //ClientUser.Client.APIClient.Init(rpcClient_UserCenterService);

            //var rpcClient_UserService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            //Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);


            //var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MallService"]);
            //Mc.Mall.Client.APIClient.Init(rpcClient_MallService);

            //开放平台
            //string opServiceUrl = WebConfig.SiteDomain_OpService;
            //var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            //Mc.OPService.Client.APIClient.Init(opService);

            //支付中心
            //string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            //var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            ////rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //积分换礼
            //string giftUrl = ConfigurationManager.AppSettings["Gift_API"];
            //var rpcClient_Gift_API = new Raven.Rpc.HttpProtocol.RpcHttpClient(giftUrl);
            //Mc.Gift.Client.APIClient.Init(rpcClient_Gift_API);

            //满赠
            string incentiveService = ConfigurationManager.AppSettings["IncentiveService"];
            var rpcClient_IncentiveService = new Raven.Rpc.HttpProtocol.RpcHttpClient(incentiveService);
            Mc.Incentive.Service.Client.APIClient.Init(rpcClient_IncentiveService);

            //MySQL初始化
            //Mc.Invite.MySQL.SQLClient.Init(System.Configuration.ConfigurationManager.ConnectionStrings["MySQL_ConnectionString"].ConnectionString);

            //3rd
            //var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            ////thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //MallCardOutSideHelper.Init(thirdMallcardClient);

            //var biApi = ConfigurationManager.AppSettings["BI_API"];
            //Mc.Invite.BIAPIClient.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(biApi, timeout: 120000), Util.Config.EnvironmentType);

            //// 付费会员
            //var prcClient_vipService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MemberPro_API"]);
            //Mc.MemberPro.Service.Client.APIClient.Init(prcClient_vipService);

            //团购
            var rpcClient_TuanService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["TuanUrl"]);
            //rpcClient_TuanService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Tuan.Service.Client.APIClient.Init(rpcClient_TuanService);


            //优惠活动
            //var rpcClient_HuiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["HuiUrl"]);
            ////rpcClient_HuiService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.Promotion.Service.Client.APIClient.Init(rpcClient_HuiService);

            //Mc.Invite.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Custom_API_Address));

            ////内容管理
            //Mc.Content.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["ContentService"]));
            //服务市场，验证是否开通
            var rpcClient_serviceMarket = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_ServiceMarket);
            Mc.AppStore.Client.APIClient.Init(rpcClient_serviceMarket);

            //var rpcClient_serviceConsume = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            //Mc.Consume.Service.Client.APIClient.Init(rpcClient_serviceConsume);


            var pmsClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["PMS_Service"]);
            Mallcoo.PMS.Client.APIClient.Init(pmsClient);

            //企微
            var enterpriseRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Enterprise_Service);
            AllAPIClient.EnterpriseAPIClient.Init(enterpriseRpc);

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
