using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing;
using Mc.Mobile.WebSite.Util;
using Mc.ClientUser.WebAPP;
using ConfigurationManager = System.Configuration.ConfigurationManager;
using Mc.ClientUser.WebAPP.Util;

namespace Mallcoo.ClientUser.WebAPP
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

            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_ClientUser_Service), timeout: 5000);
            rpcClient_UserCenterService.RegistTracing(TraceExtensionAct: TraceExtensionAct);

            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            //初始化标准版商场基础信息服务
            var mallServiceClient = new RpcHttpClient(SiteCommon.ProtocolFormat(BasicWebConfig.SiteDomain_Mall_Service), timeout: 2000);
            mallServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

            //commonServiceClient
            var commonServiceClient = new RpcHttpClient(SiteCommon.ProtocolFormat(BasicWebConfig.SiteDomain_Common_Service), timeout: 2000);
            commonServiceClient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Common.Service.Client.CommonServiceClient.Init(commonServiceClient);

            var opUrl = ConfigurationManager.AppSettings["opservice"];
            var oPServiceClient = new RpcHttpClient(opUrl);
            oPServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, BasicWebConfig.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(oPServiceClient);

            //用户中心黑名单(超时时间设置1s，不能过长，否则会导致用户中心注册登录接口受影响)
            var userRiskControlUrl = ConfigurationManager.AppSettings["UserRiskControlService"];
            var rpcClientUserRiskControlService = new RpcHttpClient(userRiskControlUrl, timeout: 1000);
            rpcClientUserRiskControlService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            UserRiskControlClient.Init(rpcClientUserRiskControlService);

            return services;
            //Error += Global_Error;
        }

        //private void Global_Error(object sender, EventArgs e)
        //{
        //    HttpContext.Current.Response.Redirect(WebConfig.SiteDomain_Mall500Error);
        //    HttpContext.Current.Response.End();
        //}
    }
}
