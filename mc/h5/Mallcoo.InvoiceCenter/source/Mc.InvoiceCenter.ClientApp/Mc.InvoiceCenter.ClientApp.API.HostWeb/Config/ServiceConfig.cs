using Mc.MallCardHelper;
using Raven.Rpc.HttpProtocol.Tracing;
using System.Configuration;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Config
{
    class ServiceConfig
    {
        public static void Init()
        {
            // 用户中心
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            rpcClient_UserCenterService.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            // 三方接口平台
            var thirdMallcardClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            thirdMallcardClient.RegistTracing(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            MallCardOutSideHelper.Init(thirdMallcardClient);

            // 微信服务地址
            string opServiceUrl = ConfigurationManager.AppSettings["OpService"];
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl);
            Mc.OPService.Client.APIClient.Init(opService);

            //商场服务
            string mallServiceUrl = ConfigurationManager.AppSettings["Service_MallService"];
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl));
        }
    }
}
