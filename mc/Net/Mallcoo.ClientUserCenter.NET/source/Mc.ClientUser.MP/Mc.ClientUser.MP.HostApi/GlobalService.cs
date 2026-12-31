//using Raven.Rpc.Tracing.WebHost;

using Mc.ClientUser.MP.Business;
using Mc.ClientUser.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing;

namespace Mc.ClientUser.MP.HostApi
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

            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));
            ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_UserCenterSevice, timeout: 4000));
            //Mc.CardVoucher.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CardVoucherService));
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CardVoucherService, timeout: 5000));
            //Mallcoo.Analytics.Api.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_BIApi, timeout: 5000));
            Mc.Consume.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_UserCenterSevice, timeout: 4000));
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MallService, timeout: 5000));

            //3rd（对齐 user-service HostWeb：出站 RegistTracing，才能与入站 DoEdit 同 TraceId 串链路）
            var rdclient = new Raven.Rpc.HttpProtocol.RpcHttpClient("", timeout: 5000);
            rdclient.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            MallCardHelper.MallCardOutSideHelper.Init(rdclient);


            //集团crm.openapi10.mallcoo.cn
            var crm_Openapi10_URL = System.Configuration.ConfigurationManager.AppSettings["Crm_Openapi10_URL"];
            var groupCrm_Tmallservice = new Raven.Rpc.HttpProtocol.RpcHttpClient(crm_Openapi10_URL, timeout: 5000);
            Mc.CRM.Service.Client.APIClient.Init(groupCrm_Tmallservice);

            //OPService
            Mc.OPService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_OpService, timeout: 5000));

            //CMXService
            Mc.CMX.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMXService, timeout: 5000));

            //付费会员
            var memberRpc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_MemberProService);
            MemberPro.Service.Client.APIClient.Init(memberRpc);

            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog", new BZLog());
            //自研AIOCR识别
            OCR.Client.Factories.OcrRecognizeServiceFactory.Init();

            //PMSService
            Mallcoo.PMS.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_PMSService, timeout: 5000));

            //初始化消息中心2服務端
            string messagecenter2Url = System.Configuration.ConfigurationManager.AppSettings["messagecenterV2"];
            //模板消息2初始化
            var rpcClient_templateMessage2 = new Raven.Rpc.HttpProtocol.RpcHttpClient(messagecenter2Url);
            Mc.MessageCenter2.Client.Std.MessageService.Init(rpcClient_templateMessage2);
            
            // 美团OP初始化
            var meiTuanOpUrl = System.Configuration.ConfigurationManager.AppSettings["MeiTuanOpUrl"];
            Mc.ClientUser.MeiTuanOP.Client.ApiClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(meiTuanOpUrl, timeout: 5000));
        }
    }
}
