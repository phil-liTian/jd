using Mallcoo.ClientUser.WebApi.TDIdentify;
using Mallcoo.ClientUser.WebApi.UserRiskControl;
using Mc.ClientUser.API.Business.Proxy;
using Mc.ClientUser.API.HostCore.Proxy;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.API.HostCore
{
    public class ServiceConfig
    {
        public static void Init()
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
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 5000);
            //rpcClient_UserCenterService.RequestContentDataHandler += (ref object data) =>
            //{
            //    var model = data as Raven.Rpc.IContractModel.IRequestModel<Raven.Rpc.IContractModel.Header>;
            //    if (model != null)
            //    {
            //        var source = Mc.ClientUser.API.HostCore.Util.HttpContextData.GetDataSource();
            //        model.Header.Source = source.HasValue ? (int)source.Value : 0;
            //    }
            //};

            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //var rpcClient_Auth = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl + "Auth/");
            //rpcClient_Auth.RegistTracing(Lib.Config.SystemID, Lib.Config.SystemName, Lib.Config.EnvironmentType);
            //ClientUser.Auth.Client.AuthAPIClient.Init(rpcClient_Auth);

            //OpenService
            string opServiceUrl = ConfigurationManager.AppSettings["OpenService"];
            var rpcClient_OPService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl, timeout: 3000);
            rpcClient_OPService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OPService);

            //猫酷卡券API
            string cardUrl = System.Configuration.ConfigurationManager.AppSettings["mallcoo_card"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardUrl, timeout: 3000);
            rpcClient_CardVoucherService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);//OPService
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);

            //猫酷卡券Service
            string couponUrl = System.Configuration.ConfigurationManager.AppSettings["CouponService"];
            var rpcClient_CouponService = new Raven.Rpc.HttpProtocol.RpcHttpClient(couponUrl, timeout: 3000);
            rpcClient_CouponService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CouponService);

            //Common 服务
            var rpcClient_CommonService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CommonService"], timeout: 3000);
            rpcClient_CommonService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Common.Service.Client.CommonServiceClient.Init(rpcClient_CommonService);

            //Mall 服务
            var rpcClient_MallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["MallService"], timeout: 3000);
            rpcClient_MallService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);

            //消费 服务
            var rpcClient_ConsumeService = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["UserCenterService"], timeout: 5000);
            rpcClient_ConsumeService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumeService);

            //3rd
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 10000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);
            //自研AIOCR识别
            OCR.Client.Factories.OcrRecognizeServiceFactory.Init();

            //PMSService
            var pmsServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PMSService"];
            var rpcClient_pmsService = new Raven.Rpc.HttpProtocol.RpcHttpClient(pmsServiceUrl);
            rpcClient_pmsService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.PMS.Client.APIClient.Init(rpcClient_pmsService);

            // 企微
            var enterpriseWxUrl = ConfigurationManager.AppSettings["EnterpriseWxService"];
            var rpcClientEnterpriseWxService = new RpcHttpClient(enterpriseWxUrl);
            rpcClientEnterpriseWxService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            EnterpriseWxApiClient.Init(rpcClientEnterpriseWxService);

            // 滑块验证码（超时时间3秒，与OPService、CouponService一致）
            var slideCaptchaUrl = ConfigurationManager.AppSettings["SlideCaptchaService"];
            var rpcClientSlideCaptchaService = new RpcHttpClient(slideCaptchaUrl, timeout: 3000);
            rpcClientSlideCaptchaService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            SlideCaptchaClient.Init(rpcClientSlideCaptchaService);

            //liteapp.service
            string liteappUrl = System.Configuration.ConfigurationManager.AppSettings["liteappService"];
            var rpcClient_liteappService = new RpcHttpClient(liteappUrl);
            rpcClient_liteappService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(rpcClient_liteappService);

            //用户中心黑名单(超时时间设置1s，不能过长，否则会导致用户中心注册登录接口受影响)
            var userRiskControlUrl = ConfigurationManager.AppSettings["UserRiskControlService"];
            var rpcClientUserRiskControlService = new RpcHttpClient(userRiskControlUrl, timeout: 1000);
            rpcClientUserRiskControlService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            UserRiskControlClient.Init(rpcClientUserRiskControlService);

            //铜盾验证(超时时间设置1s，不能过长，否则会导致用户中心注册登录接口受影响)
            var tdAPIBaseUrl = ConfigurationManager.AppSettings["TDAPI_BaseUrl"];
            var rpcClientTDAPIService = new RpcHttpClient(tdAPIBaseUrl, timeout: 1000);
            rpcClientTDAPIService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            TDIdentifyClient.Init(rpcClientTDAPIService);

            var riskCenterUrl = ConfigurationManager.AppSettings["RiskCenterService"];
            var rpcClientRiskCenterService = new RpcHttpClient(riskCenterUrl, timeout: 2000);
            rpcClientRiskCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.ClientUser.WebApi.RiskCenter.RiskCenterClient.Init(rpcClientRiskCenterService);
        }
    }
}