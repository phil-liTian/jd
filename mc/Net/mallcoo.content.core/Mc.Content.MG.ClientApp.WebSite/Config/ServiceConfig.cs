using Mc.Content.MG.ClientApp.WebSite.Util;
using Mc.MPUserIdentity.AuthService.Client;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace Mc.Content.MG.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //服务市场
            var rpcClient_serviceMarket = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_ServiceMarketService);
            //rpcClient_serviceMarket.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.AppStore.Client.APIClient.Init(rpcClient_serviceMarket);

            //ContentService
            var rpcClient_ContentService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_ContentService);
           // rpcClient_ContentService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Content.Client.APIClient.Init(rpcClient_ContentService);

            //BIService
            var rpcClient_BIService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_BI);
            Mc.DataAccess.Client.ApiClient.Init(rpcClient_BIService);

            var rpcClient_BIOpenAPIService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_OpenAPI_BI);
            Mc.BIOpenApi.Client.ApiClient.Init(rpcClient_BIOpenAPIService);

            //ParkService 车场
            var rpcClient_ParkService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Park);
            Mc.Park.Service.Client.ServiceClient.Init(rpcClient_ParkService);

            //ConsumeService 
            var rpcClient_ConsumeService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Consume);
            Mc.Consume.Service.Client.APIClient.Init(rpcClient_ConsumeService);

            //ClientUserService 
            var rpcClient_UserService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_Consume);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserService);

            // pms
            string pmsServiceUrl = System.Configuration.ConfigurationManager.AppSettings["PMS_Service"];
            var rpcClient_PmsService = new Raven.Rpc.HttpProtocol.RpcHttpClient(pmsServiceUrl);

            Mallcoo.PMS.Client.APIClient.Init(rpcClient_PmsService);

        }
    }
}