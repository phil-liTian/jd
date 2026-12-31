using Mc.ClientUser.Service;
using Mc.ClientUser.Service.Client;
using Mc.ClientUser.ThirdPartAgentOnline;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.ClientUser.Service.HostWeb.Config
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
            string userServiceUrl = System.Configuration.ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new RpcHttpClient(userServiceUrl);
            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Client.APIClient.Init(rpcClient_UserCenterService);

            //猫酷卡券API
            string cardUrl = System.Configuration.ConfigurationManager.AppSettings["mallcoo_card"];
            var rpcClient_CardVoucherService = new RpcHttpClient(cardUrl, timeout: 6000);
            rpcClient_CardVoucherService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);
            Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);
            //OPService
            string opUrl = System.Configuration.ConfigurationManager.AppSettings["opservice"];
            var rpcClient_OpService = new RpcHttpClient(opUrl, timeout: 6000);
            rpcClient_OpService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            OPService.Client.APIClient.Init(rpcClient_OpService);

            var userRiskControlUrl = System.Configuration.ConfigurationManager.AppSettings["UserRiskControlService"];
            if (!string.IsNullOrWhiteSpace(userRiskControlUrl))
            {
                var rpcClientUserRiskControl = new RpcHttpClient(userRiskControlUrl, timeout: 1000);
                rpcClientUserRiskControl.RegistTracing(TraceExtensionAct: TraceExtensionAct);
                AliPayOpenCardBlacklist.Init(rpcClientUserRiskControl);
            }
            else
            {
                AliPayOpenCardBlacklist.LogMissingConfig();
            }

            //3rd
            var rdclient = new RpcHttpClient("", timeout: 6000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);
            //MallCardHelper.MallCardOutSideHelper.TracingInstance.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);

            // 抽奖机会 2.0
            var lotteryV2RpcClient = new RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["LotteryV2Service"], timeout: 6000);
            lotteryV2RpcClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.Fun.Service.Client.APIClient.Init(lotteryV2RpcClient);


            //MallService
            var mallserviceUrl = System.Configuration.ConfigurationManager.AppSettings["mallservice"];
            var rpcClient_mallservice = new RpcHttpClient(mallserviceUrl, timeout: 6000);
            rpcClient_mallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mall.Client.APIClient.Init(rpcClient_mallservice);
            //Tmall
            var tmallserviceUrl = System.Configuration.ConfigurationManager.AppSettings["Tmallservice"];
            var rpcclient_Tmallservice = new RpcHttpClient(tmallserviceUrl, timeout: 6000);
            rpcclient_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            TaobaoProxy.Client.APIClient.Init(rpcclient_Tmallservice);

            //集团crm.openapi10.mallcoo.cn
            var crm_Openapi10_URL = System.Configuration.ConfigurationManager.AppSettings["Crm_Openapi10_URL"];

            var groupCrm_Tmallservice = new RpcHttpClient(crm_Openapi10_URL, timeout: 6000);
            groupCrm_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            CRM.Service.Client.APIClient.Init(groupCrm_Tmallservice);
            //头像上传
            var uploadwxurl = System.Configuration.ConfigurationManager.AppSettings["uploadwxurl"];
            //var uploadwxurlclient = new Raven.Rpc.HttpProtocol.RpcHttpClient(uploadwxurl, timeout: 500);
            //groupCrm_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            UploadWXAvatar.Client.APIClient.Init(uploadwxurl);

            //MemberProService
            var memberProserviceUrl = System.Configuration.ConfigurationManager.AppSettings["MemberProservice"];
            var rpcClient_MemberProservice = new RpcHttpClient(memberProserviceUrl, timeout: 6000);
            rpcClient_MemberProservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MemberPro.Service.Client.APIClient.Init(rpcClient_MemberProservice);

            //[Vcode获取服务]
            var uCodeUrl = System.Configuration.ConfigurationManager.AppSettings["Service_UCode"];
            var uCodeRpc = new RpcHttpClient(uCodeUrl, timeout: 6000);
            //uCodeRpc.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            UniqueCode.Client.UniqueCodeAPIClient.Init(uCodeRpc);

            //PMSService
            var pmsServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PMSService"];
            var rpcClient_pmsService = new RpcHttpClient(pmsServiceUrl, timeout: 6000);
            rpcClient_pmsService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.PMS.Client.APIClient.Init(rpcClient_pmsService);

            //初始化消息中心2服務端
            string messagecenter2Url = System.Configuration.ConfigurationManager.AppSettings["messagecenterV2"];
            //模板消息2初始化
            var rpcClient_templateMessage2 = new RpcHttpClient(messagecenter2Url, timeout: 6000);
            rpcClient_templateMessage2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MessageCenter2.Client.Std.MessageService.Init(rpcClient_templateMessage2);

            //IMSService
            var imsServiceUrl = System.Configuration.ConfigurationManager.AppSettings["IMSService"];
            var rpcClient_ImsServiceUrl = new RpcHttpClient(imsServiceUrl, timeout: 6000);
            rpcClient_pmsService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            IMS.Client.ServiceClient.Init(rpcClient_ImsServiceUrl);

            //OPService.WeixinCard
            string opWxCardUrl = System.Configuration.ConfigurationManager.AppSettings["wxOpservice"];
            var rpcClient_OpWxCardService = new RpcHttpClient(opWxCardUrl);
            rpcClient_OpWxCardService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            OPService.WeixinCard.Client.APIClient.Init(rpcClient_OpWxCardService);

            // 美团OP初始化
            var meiTuanOpUrl = System.Configuration.ConfigurationManager.AppSettings["MeiTuanOpUrl"];
            Mc.ClientUser.MeiTuanOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(meiTuanOpUrl, timeout: 5000));
            //liteapp.service
            string liteappUrl = System.Configuration.ConfigurationManager.AppSettings["liteappService"];
            var rpcClient_liteappService = new RpcHttpClient(liteappUrl);
            rpcClient_liteappService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(rpcClient_liteappService);
            ThirdPartAgentOnlineContext.InitObserver();
            
            // 开放平台
            var rpcClientOpenPlatformService = new RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["OpenPlatformUrl"]);
            rpcClientOpenPlatformService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            OpenPlatformServiceClient.Init(rpcClientOpenPlatformService);

            // 开放平台用户服务（open2，OpenUserID换UserID）
            var rpcClientOpenUserService = new RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["OpenUserServiceUrl"]);
            rpcClientOpenUserService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            OpenUserServiceClient.Init(rpcClientOpenUserService);

            // 抖音OP初始化
            var douYinOpUrl = System.Configuration.ConfigurationManager.AppSettings["DouYinOpUrl"];
            Mc.ClientUser.DouyinOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(douYinOpUrl, timeout: 5000));

            //自研AIOCR识别
            OCR.Client.Factories.OcrRecognizeServiceFactory.Init();
        }
    }
}
