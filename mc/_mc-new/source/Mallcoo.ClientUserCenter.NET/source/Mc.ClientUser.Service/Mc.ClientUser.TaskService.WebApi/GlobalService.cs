using Mc.ClientUser.ThirdPartAgentOnline;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.TaskService.WebApi
{
    public class GlobalService
    {
        public static void Init()
        {
            // 3rd初始化(内部读取配置Key: 3rdMallCard)
            var thirdClient = new RpcHttpClient(string.Empty, timeout: 10000);
            MallCardHelper.MallCardOutSideHelper.Init(thirdClient);
            thirdClient.RegistTracing(TraceExtensionAct: TraceExtensionAction);

            // 初始化消息中心服务端
            //ClientInit("messagecenter", (client) => MessageCenter.Client.TemplateMessageService.Init(client));
            ClientInit("messagecenter", MessageCenter.Client.Std.TemplateMessageService.Init);
            // OPService
            ClientInit("opservice", OPService.Client.APIClient.Init);
            // // Tmall
            // ClientInit("Tmallservice", TaobaoProxy.Client.APIClient.Init);
            // // CardVoucherService
            // ClientInit("cardvoucherservice", Coupon.API.Client.V1.CouponAPIClient.Init);
            // 集团crm.openapi10.mallcoo.cn
            ClientInit("Crm_Openapi10_URL", CRM.Service.Client.APIClient.Init);
            // 初始化消息中心2.0服务端
            ClientInit("messagecenterV2", MessageCenter2.Client.Std.MessageService.Init);

            //自研AIOCR识别
            OCR.Client.Factories.OcrRecognizeServiceFactory.Init();

            //StagingServiceFactory.Init(ConfigurationManager.AppSettings["TSP.AppID"], 
            //    ConfigurationManager.AppSettings["TSP.AppID.SeqMsg"],
            //    ConfigurationManager.AppSettings["TSP.AppID.BatchBonus"]);

            // 初始化后台认证用户服务
            ClientInit("CMSAuthService", MPUserIdentity.AuthService.Client.AuthAPIClient.Init);

            // 初始化IMS服务
            ClientInit("IMSService", IMS.Client.ServiceClient.Init);

            // 初始化卡券中心服务
            ClientInit("CouponCenterService", Mc.Coupon.API.Client.V1.CouponAPIClient.Init);

            ThirdPartAgentOnlineContext.InitObserver();
        }

        /// <summary>
        /// 依赖客户端SDK初始化
        /// </summary>
        /// <param name="appSettingsKey"></param>
        /// <param name="clientInitAction"></param>
        private static void ClientInit(string appSettingsKey, Action<RpcHttpClient> clientInitAction)
        {
            if (clientInitAction == null)
            {
                return;
            }
            if (string.IsNullOrWhiteSpace(appSettingsKey))
            {
                return;
            }
            var serverUrl = ConfigurationManager.AppSettings[appSettingsKey];
            if (string.IsNullOrWhiteSpace(serverUrl))
            {
                throw new ArgumentNullException(appSettingsKey);
            }
            var rpcHttpClient = new RpcHttpClient(serverUrl);
            clientInitAction(rpcHttpClient);
            rpcHttpClient.RegistTracing(TraceExtensionAct: TraceExtensionAction);
        }

        private static readonly Action<HttpResponseMessage, RpcContext, TraceLogs> TraceExtensionAction = (response, context, trace) =>
        {
            IEnumerable<string> values = null;
            if (response.RequestMessage?.Headers?.TryGetValues("RP-time", out values) ?? false)
            {
                var nginxResTime = values?.FirstOrDefault() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(nginxResTime))
                {
                    trace.Extensions.Add("NginxResTime", nginxResTime);
                }
            }
        };
    }
}
