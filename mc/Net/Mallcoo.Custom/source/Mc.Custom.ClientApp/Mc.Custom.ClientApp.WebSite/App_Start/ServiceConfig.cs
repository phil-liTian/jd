using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Custom.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
#if DEBUG
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
#endif
            Service.CommonService.Init(Mc.Custom.ClientApp.WebSite.WebConfig.EnvironmentType);
            //CustomService
            var rpcClient_CustomService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_API)));
            rpcClient_CustomService.OnRequest += RpcClient_CustomService_OnRequest;
            rpcClient_CustomService.OnResponse += RpcClient_CustomService_OnResponse;
            rpcClient_CustomService.OnError += RpcClient_CustomService_OnError;
            rpcClient_CustomService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Client.APIClient.Init(rpcClient_CustomService);
            Client.APIClient.GetInstance.RegisterTokenFunc(() =>
            {
                return HttpContextData.Token;
            });

            //ApiService
            var rpcClient_ApiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat(WebConfig.ApiSiteUrl)));
            rpcClient_ApiService.OnRequest += RpcClient_ApiService_OnRequest;
            rpcClient_ApiService.OnResponse += RpcClient_ApiService_OnResponse;
            rpcClient_ApiService.OnError += RpcClient_ApiService_OnError;
            rpcClient_ApiService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Util.McApi.Init(rpcClient_ApiService);

            //usercenter
            string userServiceUrl = ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat(userServiceUrl)), timeout: 60000);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            rpcClient_UserCenterService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);

            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

            string opServiceUrl = System.Configuration.ConfigurationManager.AppSettings["OpService"];
            var opService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat(opServiceUrl)), timeout: 60000);
            opService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            OPService.Client.APIClient.Init(opService);

            string McOpenApiUrl = ConfigurationManager.AppSettings["OpenAPI"];
            //var mcOpenApi = new Raven.Rpc.HttpProtocol.RpcHttpClient(opServiceUrl, timeout: 60000);
            //mcOpenApi.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Custom.WeiXin.McOpenApi.Init(McOpenApiUrl);
        }

        private static void RpcClient_CustomService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_CustomService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_CustomService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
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

        private static void RpcClient_UserCenterService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}