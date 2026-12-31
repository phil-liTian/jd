using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.ClientUser.BatchBonusService.HostApi
{
    public class GlobalService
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
            //3rd
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 5000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);
            //OPService
            string opUrl = System.Configuration.ConfigurationManager.AppSettings["opservice"];
            var rpcClient_OpService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opUrl);
            rpcClient_OpService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.Client.APIClient.Init(rpcClient_OpService);

            //初始化消息中心服務端
            string messagecenterUrl = System.Configuration.ConfigurationManager.AppSettings["messagecenter"];
            //Mc.MessageCenter.Client.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            Mc.MessageCenter.Client.Std.TemplateMessageService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));
            Mc.MessageCenter.Client.Std.AppPushConsumerService.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenterUrl));

            //Tmall
            var tmallserviceUrl = System.Configuration.ConfigurationManager.AppSettings["Tmallservice"];
            var rpcclient_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(tmallserviceUrl);
            rpcclient_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.TaobaoProxy.Client.APIClient.Init(rpcclient_Tmallservice);

            //集团crm.openapi10.mallcoo.cn
            var crm_Openapi10_URL = System.Configuration.ConfigurationManager.AppSettings["Crm_Openapi10_URL"];

            var groupCrm_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(crm_Openapi10_URL);
            groupCrm_Tmallservice.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.CRM.Service.Client.APIClient.Init(groupCrm_Tmallservice);
        }
    }
}
