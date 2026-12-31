using Mc.MallCardHelper;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            OPService.Client.APIClient.Init(opService);
        }
    }
}
