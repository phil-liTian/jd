using Mc.Mobile.WebSite.Util;
//using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Park.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //ParkService
            //string parkServiceUrl = ConfigurationManager.AppSettings["ParkService"];
            var rpcClient_ParkService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_Park_API), timeout: 20000);
            rpcClient_ParkService.OnRequest += RpcClient_ParkService_OnRequest;
            rpcClient_ParkService.OnResponse += RpcClient_ParkService_OnResponse;
            rpcClient_ParkService.OnError += RpcClient_ParkService_OnError;
            //rpcClient_ParkService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, BasicWebConfig.EnvironmentType);
            Client.APIClient.Init(rpcClient_ParkService);
            Client.APIClient.GetInstance.RegisterTokenFunc(() => 
            {
                return HttpContextData.Token;
            });

            //ApiService
            var rpcClient_ApiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_API), timeout: 20000);
            rpcClient_ApiService.OnRequest += RpcClient_ApiService_OnRequest;
            rpcClient_ApiService.OnResponse += RpcClient_ApiService_OnResponse;
            rpcClient_ApiService.OnError += RpcClient_ApiService_OnError;
            //rpcClient_ApiService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, BasicWebConfig.EnvironmentType);
            Util.McApi.Init(rpcClient_ApiService);

            Mallcoo.XmlConfigHelper.ExtendHelper.SetXmlConfigUrl(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["InnerConfig"]);

        }

        private static void RpcClient_ParkService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ParkService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ParkService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }


        private static void RpcClient_ApiService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ApiService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ApiService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}