using Raven.Rpc.HttpProtocol;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.HttpProtocol.Tracing;
using Mc.Mall.ClientApp.API.HostCore.Util;
//using Mc.MessageCenter.Client.Std;
using System.Net.Http;
using Raven.Rpc.Tracing;
using Mallcoo.H5.PageRedirect.Filter;
using Mc.Mall.ClientApp.Service.Proxy;

namespace Mc.Mall.ClientApp.API.HostCore.Config
{
    public static class ServiceConfig
    {
        public static void InitClient(this IServiceCollection services)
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

            // 注册 2.0发券接口
            var carkVoucherClient_v2 = new RpcHttpClient(WebConfig.Service_Coupon_v2, timeout: 3000);
            carkVoucherClient_v2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(carkVoucherClient_v2);

            //支付中心
            var payCenterClient = new RpcHttpClient(WebConfig.Service_Pay, timeout: 3000);
            payCenterClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.PayCenter.Client.PayService.Init(payCenterClient);


            //初始化标准版商场基础信息服务
            var mallServiceClient = new RpcHttpClient(WebConfig.Service_Mall, timeout: 3000);
            mallServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //初始化消息中心服務端
            //var msgServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            //msgServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //AppPushConsumerService.Init(msgServiceClient);

            //api.mallcoo.cn
            var apiProjectClient = new RpcHttpClient(WebConfig.Api_Project, timeout: 3000);
            apiProjectClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ApiClient.Init(apiProjectClient);

            //模板消息
            //var messageServiceClient = new RpcHttpClient(WebConfig.Service_MessageCenter, timeout: 3000);
            //messageServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //TemplateMessageService.Init(messageServiceClient);

            #region 消息中心客户端初始化2.0            
            var templateMessageService2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_MessageCenter2,timeout:3000);
            templateMessageService2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //Mc.MessageCenter2.Client.MessageService.Init(templateMessageService2);
            Mc.MessageCenter2.Client.Std.MessageService.Init(templateMessageService2);
            #endregion

            //付费会员
            var vipServiceClient = new RpcHttpClient(WebConfig.Service_VIP, timeout: 3000);
            vipServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MemberPro.Service.Client.APIClient.Init(vipServiceClient);

            //初始化消息队列服务
            Mc.PromotionMQ.Client.RabbitMQClient.Init(WebConfig.RabbitMq_Connection_String);
            //初始化活动报名退的消息队列
            Mc.ActivitySignMQ.Client.RabbitActivityMQClient.Init(WebConfig.RabbitMq_Connection_String);            

            //优惠
            var commPageServiceClient = new RpcHttpClient(WebConfig.ParkDiscount_Service, timeout: 4000);
            commPageServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            // 由于netstandard里面的dll和Mc.Park.DiscountCore一样了所以改名用Mc.Discount.Service
            //Mc.Park.DiscountService.Client.ServiceClient.Init(commPageServiceClient);
            Mc.Discount.Service.Client.ServiceClient.Init(commPageServiceClient);            
            // 开票业务
            var invoiceCenterClient = new RpcHttpClient(WebConfig.InvoiceCenter_API, timeout: 4000);
            invoiceCenterClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.InvoiceCenter.Client.APIClient.Init(invoiceCenterClient);

            //优惠核心
            var discountCoreClient = new RpcHttpClient(WebConfig.Park_Discount, timeout: 4000);
            discountCoreClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Park.DiscountCore.Client.ServiceClient.Init(discountCoreClient);
            //CommonService
            var commonServcieClient = new RpcHttpClient(WebConfig.Common_Service, timeout: 3000);
            commonServcieClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Common.Service.Client.CommonServiceClient.Init(commonServcieClient);
            // 滑块验证码
            var rpcClientSlideCaptchaService = new RpcHttpClient(WebConfig.Common_Code_Service, timeout: 3000);
            rpcClientSlideCaptchaService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            SlideCaptchaClient.Init(rpcClientSlideCaptchaService);

            // 定制服务配置可选，不影响未接入商场的原有接口。
            if (!string.IsNullOrWhiteSpace(WebConfig.Service_Custom))
            {
                var customServiceClient = new RpcHttpClient(WebConfig.Service_Custom, timeout: 3000);
                customServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
                ZhongHuanIdentityClient.Init(customServiceClient);
            }

            System.Threading.ThreadPool.SetMinThreads(100, 100);
            //Redire重定向组件初始化
            RedirectManager.Init();
        }
    }
}
