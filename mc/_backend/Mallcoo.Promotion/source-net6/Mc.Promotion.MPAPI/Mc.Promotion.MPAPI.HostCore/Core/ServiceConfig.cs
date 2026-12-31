using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing;

namespace Mc.Promotion.MPAPI.HostCore.Core
{
    /// <summary>
    /// 
    /// </summary>
    public static class ServiceConfig
    {
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="services"></param>
        public static void InitClient(this IServiceCollection services)
        {
            WebConfig.Init();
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

            // 注册接口
            Mc.MPUserIdentity.AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.ServiceDomain_MPAuth));

            // 卡券
            Mc.Coupon.API.Client.V1.CouponAPIClient.Init(new RpcHttpClient(WebConfig.Coupon_Service2,timeout:5000));
            //用户
            Mc.ClientUser.Service.Client.APIClient.Init(new RpcHttpClient(WebConfig.User_Service));

            // PMS 维保
          /*  var rpcClient_Pms = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.PMS_Service);
            Mallcoo.PMS.Client.APIClient.Init(rpcClient_Pms);*/

        }
    }
}
