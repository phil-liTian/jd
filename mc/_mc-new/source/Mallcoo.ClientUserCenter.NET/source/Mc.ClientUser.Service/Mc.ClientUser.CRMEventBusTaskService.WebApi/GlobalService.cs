using Mc.ClientUser.ThirdPartAgentOnline;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.CRMEventBusTaskService.WebApi
{
    public class GlobalService
    {
        public static void Init()
        {
            // 3rd初始化(内部读取配置Key: 3rdMallCard)
            var thirdClient = new RpcHttpClient(string.Empty, timeout: 10000);
            MallCardHelper.MallCardOutSideHelper.Init(thirdClient);
            thirdClient.RegistTracing(TraceExtensionAct: TraceExtensionAction);

            // 美团OP初始化
            ClientInit("MeiTuanOpUrl", Mc.ClientUser.MeiTuanOP.Client.ApiClient.Init);

            // 抖音OP初始化
            ClientInit("DouYinOpUrl", Mc.ClientUser.DouyinOP.Client.ApiClient.Init);

            ThirdPartAgentOnlineContext.InitObserver();

            // OPService
            ClientInit("opservice", OPService.Client.APIClient.Init);

            //OPService.WeixinCard
            ClientInit("wxOpservice", OPService.WeixinCard.Client.APIClient.Init);

            // 集团crm.openapi10.mallcoo.cn
            ClientInit("Crm_Openapi10_URL", CRM.Service.Client.APIClient.Init);

            // 初始化消息中心服务端
            ClientInit("messagecenter", MessageCenter.Client.Std.TemplateMessageService.Init);
            
            // 初始化消息中心2.0服务端
            ClientInit("messagecenterV2", MessageCenter2.Client.Std.MessageService.Init);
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
