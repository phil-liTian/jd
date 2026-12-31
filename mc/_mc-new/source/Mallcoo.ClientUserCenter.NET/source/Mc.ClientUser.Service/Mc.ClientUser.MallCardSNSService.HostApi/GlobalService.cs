using Mc.ClientUser.ThirdPartAgentOnline;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace Mc.ClientUser.MallCardSNSService.HostApi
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
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 6000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);

            string opUrl = ConfigurationManager.AppSettings["opservice"];
            var rpcClient_OpService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opUrl);
            OPService.Client.APIClient.Init(rpcClient_OpService);
            rpcClient_OpService.RegistTracing(TraceExtensionAct: TraceExtensionAct);

            string tmallserviceUrl = ConfigurationManager.AppSettings["Tmallservice"];
            var rpcClient_tmallService = new Raven.Rpc.HttpProtocol.RpcHttpClient(tmallserviceUrl);
            TaobaoProxy.Client.APIClient.Init(rpcClient_tmallService);
            rpcClient_tmallService.RegistTracing(TraceExtensionAct: TraceExtensionAct);

            // 美团OP初始化
            var meiTuanOpUrl = System.Configuration.ConfigurationManager.AppSettings["MeiTuanOpUrl"];
            Mc.ClientUser.MeiTuanOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(meiTuanOpUrl, timeout: 5000));
            //OPService.WeixinCard
            string opWxCardUrl = System.Configuration.ConfigurationManager.AppSettings["wxOpservice"];
            var rpcClient_OpWxCardService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opWxCardUrl);
            rpcClient_OpWxCardService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.OPService.WeixinCard.Client.APIClient.Init(rpcClient_OpWxCardService);

            // 抖音OP初始化
            var douYinOpUrl = System.Configuration.ConfigurationManager.AppSettings["DouYinOpUrl"];
            Mc.ClientUser.DouyinOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(douYinOpUrl, timeout: 5000));

            ThirdPartAgentOnlineContext.InitObserver();
        }
    }
}
