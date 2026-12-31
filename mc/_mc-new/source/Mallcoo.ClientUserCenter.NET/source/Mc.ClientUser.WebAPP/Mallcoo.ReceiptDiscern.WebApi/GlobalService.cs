using Mc.ClientUser.API.Business.DiscernService;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mallcoo.ReceiptDiscern.WebApi
{
    public static class GlobalService
    {
        public static IServiceCollection InitGlobalService(this IServiceCollection services)
        {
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

            //UserCenterService
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new RpcHttpClient(userServiceUrl, timeout: 5000);

            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //OpenService
            string opServiceUrl = ConfigurationManager.AppSettings["OpenService"];
            var rpcClient_OPService = new RpcHttpClient(opServiceUrl, timeout: 3000);
            rpcClient_OPService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //猫酷卡券API
            string cardUrl = ConfigurationManager.AppSettings["mallcoo_card"];
            var rpcClient_CardVoucherService = new RpcHttpClient(cardUrl, timeout: 3000);
            rpcClient_CardVoucherService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);//OPService
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //猫酷卡券Service
            string couponUrl = ConfigurationManager.AppSettings["CouponService"];
            var rpcClient_CouponService = new RpcHttpClient(couponUrl, timeout: 3000);
            rpcClient_CouponService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

            //消息中心服务
            var rpcClient_MessageService = new RpcHttpClient(ConfigurationManager.AppSettings["MessageService"], timeout: 3000);
            rpcClient_MessageService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(rpcClient_MessageService);

            //Common 服务
            var rpcClient_CommonService = new RpcHttpClient(ConfigurationManager.AppSettings["CommonService"], timeout: 3000);
            rpcClient_CommonService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Common.Service.Client.CommonServiceClient.Init(rpcClient_CommonService);

            //Mall 服务
            var rpcClient_MallService = new RpcHttpClient(ConfigurationManager.AppSettings["MallService"], timeout: 3000);
            rpcClient_MallService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);

            //消费 服务
            var rpcClient_ConsumeService = new RpcHttpClient(ConfigurationManager.AppSettings["UserCenterService"], timeout: 5000);
            rpcClient_ConsumeService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumeService);

            //3rd
            var rdclient = new RpcHttpClient("", timeout: 10000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MallCardHelper.MallCardOutSideHelper.Init(rdclient);
            //自研AIOCR识别
            Mc.OCR.Client.Factories.OcrRecognizeServiceFactory.Init();
            //自研AIOCR识别集团商场
            OcrRecognizeGroupMallServiceFactory.Init();

            //PMSService
            var pmsServiceUrl = ConfigurationManager.AppSettings["PMSService"];
            var rpcClient_pmsService = new RpcHttpClient(pmsServiceUrl);
            rpcClient_pmsService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            PMS.Client.APIClient.Init(rpcClient_pmsService);

            return services;
        }
    }
}
