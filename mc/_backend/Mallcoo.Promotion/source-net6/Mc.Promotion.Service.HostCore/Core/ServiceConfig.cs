using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.Promotion.Service.HostCore.Core
{
    public static class ServiceConfig
    {        
        public static void InitClient(this IServiceCollection services)
        {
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
            var rpcClient_UserCenterService = new RpcHttpClient(WebConfig.Service_User, timeout: 5000);
            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2, timeout: 3000);
            carkVoucherClient_v2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            //优惠核心
            var commpageClient = new RpcHttpClient(WebConfig.ParkDiscount_Service, timeout: 4000);
            commpageClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Discount.Service.Client.ServiceClient.Init(commpageClient);

            //优惠核心
            var discountCoreClient = new RpcHttpClient(WebConfig.Park_Discount, timeout: 4000);
            discountCoreClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);
            // 开票--发票中心
            var billingClient = new RpcHttpClient(WebConfig.InvoiceCenter_API, timeout: 5000);
            billingClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.InvoiceCenter.Client.APIClient.Init(billingClient);

            /* var hfStagClient = new RpcHttpClient(WebConfig.TSPAppID, timeout: 10000);
             hfStagClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);*/
            //初始化消息队列服务
            Mc.PromotionMQ.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);
            //初始化活动报名退的消息队列
            Mc.ActivitySignMQ.Client.RabbitActivityMQClient.Init(WebConfig.RabbitMq_Connection_String);
            // 付费会员
            var rpcClient_serviceVip = new RpcHttpClient(WebConfig.Service_VIP,timeout:5000);
            rpcClient_serviceVip.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_serviceVip);

            var payCenterClient = new RpcHttpClient(WebConfig.Service_Pay, timeout: 5000);
            payCenterClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.PayCenter.Client.PayService.Init(payCenterClient);

            System.Threading.ThreadPool.SetMinThreads(100, 100);
        }
    }
}
