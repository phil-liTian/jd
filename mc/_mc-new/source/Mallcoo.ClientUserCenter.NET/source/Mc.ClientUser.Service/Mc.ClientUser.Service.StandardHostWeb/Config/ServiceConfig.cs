using Mc.ClientUser.ThirdPartAgentOnline;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.ClientUser.Service.HostCore.Config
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
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl);
            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //猫酷卡券API
            string cardUrl = System.Configuration.ConfigurationManager.AppSettings["mallcoo_card"];
            var rpcClient_CardVoucherService = new Raven.Rpc.HttpProtocol.RpcHttpClient(cardUrl,timeout:6000);
            rpcClient_CardVoucherService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            //Mc.CardVoucher.Service.Client.APIClient.Init(rpcClient_CardVoucherService);
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(rpcClient_CardVoucherService);
            //OPService
            string opUrl = System.Configuration.ConfigurationManager.AppSettings["opservice"];
            var rpcClient_OpService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opUrl, timeout: 6000);
            rpcClient_OpService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OpService);

            //初始化消息中心服務端
            string messagecenterUrl = System.Configuration.ConfigurationManager.AppSettings["messagecenter"];
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            //模板消息初始化
            var rpcClient_templateMessage = new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl, timeout: 6000);
            rpcClient_templateMessage.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(rpcClient_templateMessage);
            //app消息初始化
            var rpcClient_appPush = new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl, timeout: 6000);
            rpcClient_appPush.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(rpcClient_appPush);
            //3rd
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 6000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);
            //MallCardHelper.MallCardOutSideHelper.TracingInstance.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);

            //抽奖
            string lotteryUrl = System.Configuration.ConfigurationManager.AppSettings["lottery_Service"];
            var rpcClient_lottery = new Raven.Rpc.HttpProtocol.RpcHttpClient(lotteryUrl, timeout: 6000);
            rpcClient_lottery.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Lottery.Service.Client.APIClient.Init(rpcClient_lottery);
            // 抽奖机会 2.0
            var lotteryV2RpcClient = new RpcHttpClient(System.Configuration.ConfigurationManager.AppSettings["LotteryV2Service"], timeout: 6000);
            lotteryV2RpcClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.Fun.Service.Client.APIClient.Init(lotteryV2RpcClient);
            

            //MallService
            var mallserviceUrl = System.Configuration.ConfigurationManager.AppSettings["mallservice"];
            var rpcClient_mallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallserviceUrl, timeout: 6000);
            rpcClient_mallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(rpcClient_mallservice);
            //Tmall
            var tmallserviceUrl = System.Configuration.ConfigurationManager.AppSettings["Tmallservice"];
            var rpcclient_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(tmallserviceUrl, timeout: 6000);
            rpcclient_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.TaobaoProxy.Client.APIClient.Init(rpcclient_Tmallservice);

            //集团crm.openapi10.mallcoo.cn
            var crm_Openapi10_URL = System.Configuration.ConfigurationManager.AppSettings["Crm_Openapi10_URL"];

            var groupCrm_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(crm_Openapi10_URL, timeout: 6000);
            groupCrm_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.CRM.Service.Client.APIClient.Init(groupCrm_Tmallservice);
            //头像上传
            var uploadwxurl = System.Configuration.ConfigurationManager.AppSettings["uploadwxurl"];
            //var uploadwxurlclient = new Raven.Rpc.HttpProtocol.RpcHttpClient(uploadwxurl, timeout: 500);
            //groupCrm_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.ClientUser.UploadWXAvatar.Client.APIClient.Init(uploadwxurl);

            //MemberProService
            var memberProserviceUrl = System.Configuration.ConfigurationManager.AppSettings["MemberProservice"];
            var rpcClient_MemberProservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(memberProserviceUrl, timeout: 6000);
            rpcClient_MemberProservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MemberPro.Service.Client.APIClient.Init(rpcClient_MemberProservice);

            //[Vcode获取服务]
            var uCodeUrl = System.Configuration.ConfigurationManager.AppSettings["Service_UCode"];
            var uCodeRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(uCodeUrl, timeout: 6000);
            //uCodeRpc.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(uCodeRpc);

            //PMSService
            var pmsServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PMSService"];
            var rpcClient_pmsService = new Raven.Rpc.HttpProtocol.RpcHttpClient(pmsServiceUrl, timeout: 6000);
            rpcClient_pmsService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.PMS.Client.APIClient.Init(rpcClient_pmsService);

            //初始化消息中心2服務端
            string messagecenter2Url = System.Configuration.ConfigurationManager.AppSettings["messagecenterV2"];
            //模板消息2初始化
            var rpcClient_templateMessage2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenter2Url, timeout: 6000);
            rpcClient_templateMessage2.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.MessageCenter2.Client.Std.MessageService.Init(rpcClient_templateMessage2);

            //IMSService
            var imsServiceUrl = System.Configuration.ConfigurationManager.AppSettings["IMSService"];
            var rpcClient_ImsServiceUrl = new Raven.Rpc.HttpProtocol.RpcHttpClient(imsServiceUrl, timeout: 6000);
            rpcClient_pmsService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            IMS.Client.ServiceClient.Init(rpcClient_ImsServiceUrl);

            //OPService.WeixinCard
            string opWxCardUrl = System.Configuration.ConfigurationManager.AppSettings["wxOpservice"];
            var rpcClient_OpWxCardService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opWxCardUrl);
            rpcClient_OpWxCardService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.WeixinCard.Client.APIClient.Init(rpcClient_OpWxCardService);

            // 美团OP初始化
            var meiTuanOpUrl = System.Configuration.ConfigurationManager.AppSettings["MeiTuanOpUrl"];
            Mc.ClientUser.MeiTuanOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(meiTuanOpUrl, timeout: 5000));
            //liteapp.service
            string liteappUrl = System.Configuration.ConfigurationManager.AppSettings["liteappService"];
            var rpcClient_liteappService = new Raven.Rpc.HttpProtocol.RpcHttpClient(liteappUrl);
            rpcClient_liteappService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.Init(rpcClient_liteappService);
            ThirdPartAgentOnlineContext.InitObserver();

            // 抖音OP初始化
            var douYinOpUrl = System.Configuration.ConfigurationManager.AppSettings["DouYinOpUrl"];
            Mc.ClientUser.DouyinOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(douYinOpUrl, timeout: 5000));

            //自研AIOCR识别
            OCR.Client.Factories.OcrRecognizeServiceFactory.Init();
        }
    }
}
