using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Custom.OpenAPI.HostWeb.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // UserCenterService
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            // 定制站点
            var customServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["CustomService"]);
            Mc.Custom.Client.APIClient.Init(customServiceClient);

            var rpcClient_ConsumService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 60000);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumService);
        }
    }
}