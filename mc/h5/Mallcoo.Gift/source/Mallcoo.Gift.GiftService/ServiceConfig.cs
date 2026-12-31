using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using Mc.MallCardHelper;

namespace Mallcoo.Gift.GiftService
{
    public class ServiceConfig
    {
        public static void Init()
        {
            log4net.Config.XmlConfigurator.Configure();

            string cardVoucherServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardVoucherServiceUrl);
            rpcClient_CardVoucherService.OnRequest += RpcClient_Service_OnRequest;
            rpcClient_CardVoucherService.OnResponse += RpcClient_Service_OnResponse;
            rpcClient_CardVoucherService.OnError += RpcClient_Service_OnError;
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            // 消息中心
            var _messageCenterServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["MessageCenterService"]);
            Mc.MessageCenter.Client.TemplateMessageService.Init(_messageCenterServiceClient);

            MallCardOutSideHelper.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(""));

            // 用户中心
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            // 资格惠核心
            string ParkDiscountServiceUrl = ConfigurationManager.AppSettings["ParkDiscountServiceUrl"];
            Mc.Park.DiscountService.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ParkDiscountServiceUrl));
            //金额优惠核心
            Mc.Park.DiscountCore.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Park_Discount"]));
        }

        private static void RpcClient_Service_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
        }

        private static void RpcClient_Service_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
        }

        private static void RpcClient_Service_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
        }
    }
}
