using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.HostCore.Core
{
    public class ServiceConfig
    {
        public static void Init()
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

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2, timeout: 3000);
            carkVoucherClient_v2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            //优惠核心
            var commpageClient = new RpcHttpClient(WebConfig.ParkDiscount_Service,timeout:4000);
            commpageClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Park.DiscountService.Client.ServiceClient.Init(commpageClient);

            // 开票--发票中心
            var billingClient = new RpcHttpClient(WebConfig.InvoiceCenter_API, timeout: 5000);
            billingClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.InvoiceCenter.Client.APIClient.Init(billingClient);

            System.Threading.ThreadPool.SetMinThreads(100, 100);
        }
    }
}
