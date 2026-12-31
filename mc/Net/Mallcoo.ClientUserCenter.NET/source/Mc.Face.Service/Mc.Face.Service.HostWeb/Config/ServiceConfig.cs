using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.Face.Service.HostWeb.Config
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
            ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);
            //3rd
            var rdclient = new RpcHttpClient("", timeout: 3500);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);
            //MallCardHelper.MallCardOutSideHelper.TracingInstance.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            ThreadPool.SetMinThreads(100, 100);
        }
    }
}
