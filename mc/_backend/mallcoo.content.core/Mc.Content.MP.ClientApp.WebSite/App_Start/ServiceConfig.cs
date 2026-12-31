using Mc.Content.MP.ClientApp.WebSite.Areas.Advers.Utils;
using Mc.Content.MP.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var authClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService);
            authClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            AuthAPIClient.Init(authClient);

            //UserCenterService
            string userServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserCenterService"];
            string cardServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);



            //mallservice
            string mallServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MallService"];
            var mallServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl);
            //mallServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //团购服务
            string tuanServiceUrl = WebConfig.Tuan_Service;
            var tuanServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(tuanServiceUrl);
            Mc.Tuan.Service.Client.APIClient.Init(tuanServiceClient);

            //服务市场
            var rpcClient_serviceMarket = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_ServiceMarket);
            Mc.AppStore.Client.APIClient.Init(rpcClient_serviceMarket);

            string lotteryServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["LotteryServiceUrl"];
            var lotteryServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryServiceUrl);
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            string cardService2Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CardVoucherService2"];
            var rpcClient_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardService2Url);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

   // pms
            string pmsServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PMS_Service"];
            var rpcClient_PmsService = new Raven.Rpc.HttpProtocol.RpcHttpClient(pmsServiceUrl);
            
            Mallcoo.PMS.Client.APIClient.Init(rpcClient_PmsService);

            var biOpenServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["BiOpenService"]);
            biOpenServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            BiOpenServiceClient.Init(biOpenServiceClient);

            string discountServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscount_Service"];
            var rpcClient_DiscountService = new Raven.Rpc.HttpProtocol.RpcHttpClient(discountServiceUrl);
            Mc.Park.DiscountService.Client.ServiceClient.Init(rpcClient_DiscountService);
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