using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.Gift.MP.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
#if DEBUG
            //解决接口调用异常 请求被中止: 未能创建 SSL/TLS 安全通道。
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
#endif
            //UserCenterService
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            string uniqueCodeServiceUrl = ConfigurationManager.AppSettings["UniqueCodeService"];
            string giftServiceUrl = ConfigurationManager.AppSettings["GiftService"];
            string kouBeiService = ConfigurationManager.AppSettings["MPKouBeiService"];
            string VIPCardService = ConfigurationManager.AppSettings["VIPCardService"];
            


            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            rpcClient_CardVoucherService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_CardVoucherService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_CardVoucherService.OnError += RpcClient_UserCenterService_OnError;
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            var rpcClient_UniqueCodeService = new Raven.Rpc.HttpProtocol.RpcHttpClient(uniqueCodeServiceUrl);
            rpcClient_UniqueCodeService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UniqueCodeService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UniqueCodeService.OnError += RpcClient_UserCenterService_OnError;
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(rpcClient_UniqueCodeService);


            var rpcClient_GiftServiceUrl = new Raven.Rpc.HttpProtocol.RpcHttpClient(giftServiceUrl);
            Mc.Gift.Client.APIClient.Init(rpcClient_GiftServiceUrl);

            var rpcClient_GiftThirdServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            Mc.MallCardHelper.MallCardOutSideHelper.Init(rpcClient_GiftThirdServiceClient);

            // 消息中心
            var messageCenterServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["MessageCenterService"]);
            Mc.MessageCenter.Client.TemplateMessageService.Init(messageCenterServiceClient);

            string customConfigServiceUrl = ConfigurationManager.AppSettings["CustomConfigService"];
            var rpcClient_customConfigService = new Raven.Rpc.HttpProtocol.RpcHttpClient(customConfigServiceUrl);
            Mc.Custom.Client.APIClient.Init(rpcClient_customConfigService);


            // 口碑券
            var rpcClient_KouBeiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(kouBeiService);
            Mallcoo.KoubeiTicket.Service.Client.APIClient.Init(rpcClient_KouBeiService);

            // 付费会员
            var rpcClient_VIPCardService = new Raven.Rpc.HttpProtocol.RpcHttpClient(VIPCardService);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_VIPCardService);

            // 商场服务
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));
            // 优惠核心
            string ParkDiscountServiceUrl = ConfigurationManager.AppSettings["ParkDiscountServiceUrl"];
            Mc.Park.DiscountService.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ParkDiscountServiceUrl));
            //消息中心2.0
            string MessageCenterV2ServiceUrl = ConfigurationManager.AppSettings["MessageCenterV2Service"];
            Mc.MessageCenter2.Client.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MessageCenterV2ServiceUrl));
            // 优惠核心
            Mc.Park.DiscountCore.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Park_Discount"]));
            //支付中心
            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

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