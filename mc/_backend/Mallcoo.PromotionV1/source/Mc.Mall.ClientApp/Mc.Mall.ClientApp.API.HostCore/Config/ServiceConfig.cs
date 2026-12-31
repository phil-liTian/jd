using Mc.CardVoucher.Service.Client;
using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Mall.ClientApp.API.HostCore.Util;
using Mc.MessageCenter.Client;
using System.Net.Http;
using Raven.Rpc.Tracing;

namespace Mc.Mall.ClientApp.API.HostCore.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //初始化配置信息
            WebConfig.Init();

            Action<HttpResponseMessage, RpcContext, TraceLogs> TraceExtensionAct = (response, context, trace) =>
            {
                IEnumerable<string> values = null;
                response.RequestMessage?.Headers?.TryGetValues("RP-time", out values);
                string nginxResTime = values?.FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(nginxResTime))
                {
                    trace.Extensions.Add("NginxResTime", nginxResTime);
                }
            };

            //初始化用户中心服务
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 5000);
            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //初始化OPService的接口服务
            var rpcClient_OPService = new RpcHttpClient(WebConfig.Service_OPService, timeout: 1000);
            rpcClient_OPService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //初始化卡券系统接口
            var carkVoucherClient = new RpcHttpClient(WebConfig.Service_Coupon, timeout: 3000);
            carkVoucherClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            CardVoucher.Service.Client.APIClient.Init(carkVoucherClient);

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2, timeout: 3000);
            carkVoucherClient_v2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            //集团券
            var couponthirdClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Couponthird_Service, timeout: 3000);
            couponthirdClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.CouponThird.API.Client.CouponThirdAPIClient.Init(couponthirdClient);

            //支付中心
            var payCenterClient = new RpcHttpClient(WebConfig.Service_Pay,timeout:3000);
            payCenterClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.PayCenter.Client.PayService.Init(payCenterClient);


            //初始化标准版商场基础信息服务
            var mallServiceClient = new RpcHttpClient(WebConfig.Service_Mall, timeout: 3000);
            mallServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //初始化消息中心服務端
            var msgServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            msgServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            AppPushConsumerService.Init(msgServiceClient);

            //api.mallcoo.cn
            var apiProjectClient = new RpcHttpClient(WebConfig.Api_Project, timeout: 3000);
            apiProjectClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ApiClient.Init(apiProjectClient);

            //模板消息
            var messageServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            messageServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            TemplateMessageService.Init(messageServiceClient);

            #region 消息中心客户端初始化2.0
            string messageServiceClient2 = ConfigurationManager.AppSettings["Service_MessageCenter2"];
            var templateMessageService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(messageServiceClient2);
            Mc.MessageCenter2.Client.MessageService.Init(templateMessageService2);
            #endregion

            //付费会员
            var vipServiceClient = new RpcHttpClient(WebConfig.Service_VIP, timeout: 3000);
            vipServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MemberPro.Service.Client.APIClient.Init(vipServiceClient);

            //初始化消息队列服务
            Mc.PromotionMQ.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);

            //优惠
            var commPageServiceClient = new RpcHttpClient(WebConfig.ParkDiscount_Service, timeout: 4000);
            commPageServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Park.DiscountService.Client.ServiceClient.Init(commPageServiceClient);

            // 开票业务
            var invoiceCenterClient = new RpcHttpClient(WebConfig.InvoiceCenter_API, timeout: 4000);
            invoiceCenterClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.InvoiceCenter.Client.APIClient.Init(invoiceCenterClient);

            //优惠核心
            var discountCoreClient = new RpcHttpClient(WebConfig.Park_Discount, timeout: 4000);
            discountCoreClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);

            System.Threading.ThreadPool.SetMinThreads(100, 100);

        }
    }
}
