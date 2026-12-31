using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using ConfigurationManager = Mallcoo.AspNetCore.ConfigurationManager;

namespace Mc.Gift.ClientApp.API.HostCore.Config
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

            //string cardServiceUrl = ConfigurationManager.AppSettings["CardVoucherService"];
            //var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardServiceUrl);
            //rpcClient_CardVoucherService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);

            // MessageCenterService
            //var messageCenterServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["MessageCenterService"]);
            //messageCenterServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.MessageCenter.Client.TemplateMessageService.Init(messageCenterServiceClient);


            var ThirdServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            ThirdServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            MallCardHelper.MallCardOutSideHelper.Init(ThirdServiceClient);


            string cardService2Url = ConfigurationManager.AppSettings["CardVoucherService2"];
            var rpcClient_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardService2Url);
            rpcClient_CouponService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

            //// 定制站点
            //var customServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomService"]);
            //customServiceClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mc.Custom.Client.APIClient.Init(customServiceClient);

            //支付中心
            string payCenterUrl = ConfigurationManager.AppSettings["PayCenterUrl"];
            var rpcClient_PayCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(payCenterUrl);
            rpcClient_PayCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenterService);

            //// 口碑券
            //string kouBeiService = ConfigurationManager.AppSettings["MPKouBeiService"];
            //var rpcClient_KouBeiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(kouBeiService);
            //rpcClient_KouBeiService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            //Mallcoo.KoubeiTicket.Service.Client.APIClient.Init(rpcClient_KouBeiService);

            // 付费会员
            var rpcClient_VIPCardService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["VIPCardService"]);
            rpcClient_VIPCardService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_VIPCardService);

            // 优惠核心
            string ParkDiscountServiceUrl = ConfigurationManager.AppSettings["Discount_Service"];
            var DiscountService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ParkDiscountServiceUrl);
            DiscountService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ZGDiscount.Service.Client.ServiceClient.Init(DiscountService);

            //消息中心2.0
            string MessageCenterV2ServiceUrl = ConfigurationManager.AppSettings["MessageCenterV2Service"];
            Mc.MessageCenter2.Client.Std.MessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(MessageCenterV2ServiceUrl));

            //优惠核心
            Mc.DiscountCore.Client.ServiceClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["Park_Discount_Service"]));


            //mall2service
            string mall2ServiceUrl = ConfigurationManager.AppSettings["Mall2_service"];
            var rpcClient_Mall2Service = new Raven.Rpc.HttpProtocol.RpcHttpClient(mall2ServiceUrl);
            rpcClient_Mall2Service.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.MallService.Client.APIClient.Init(rpcClient_Mall2Service);

            //common.service.Client
            var rpcClient_CommonService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["common_service"]);
            rpcClient_CommonService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Common.Service.Client.CommonServiceClient.Init(rpcClient_CommonService);

            //mallservice
            string mallServiceUrl = ConfigurationManager.AppSettings["Mall_service"];
            var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl);
            rpcClient_MallService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);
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
