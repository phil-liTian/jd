using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Content.ClientApp.MQService.Client;

namespace Mc.Content.ClientApp.WebApi.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //UserCenterService
            string userServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);


            string cardService2Url = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["CardVoucherService2"];
            var rpcClient_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardService2Url);
            rpcClient_CouponService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

            string mallServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["SiteDomain_MallService"];
            var mallServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl);
            mallServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);


            string lotteryServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["LotteryServiceUrl"];
            var lotteryServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryServiceUrl);
            lotteryServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Lottery.Service.Client.APIClient.Init(lotteryServiceClient);

            var wenJuanWangServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 4000);
            wenJuanWangServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Survey.Client.WenJuanWangAPIClient.Init(wenJuanWangServiceClient);

            //parkDiscountService
            string parkDiscountServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscountService"];
            var rpcClient_ParkDiscountService = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkDiscountServiceUrl, timeout: 60000);
            rpcClient_ParkDiscountService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Park.DiscountService.Client.ServiceClient.Init(rpcClient_ParkDiscountService);
            Mc.ZGDiscount.Service.Client.ServiceClient.Init(rpcClient_ParkDiscountService);

            RabbitMQClient.Init(Util.Config.RabbitMq_Connection_String);
        }

        private static void RpcClient_UserCenterService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContex)
        {
            ;
        }
    }
}
