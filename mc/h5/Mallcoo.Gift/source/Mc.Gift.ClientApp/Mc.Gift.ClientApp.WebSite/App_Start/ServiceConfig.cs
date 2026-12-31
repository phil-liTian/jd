using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Gift.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var rpcClient_GiftService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_API)));
            rpcClient_GiftService.OnRequest += rpcClient_GiftService_OnRequest;
            rpcClient_GiftService.OnResponse += rpcClient_GiftService_OnResponse;
            rpcClient_GiftService.OnError += rpcClient_GiftService_OnError;
            rpcClient_GiftService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Client.APIClient.Init(rpcClient_GiftService);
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
            ClientUser.Client.APIClient.Init(rpcClient_UserCenterService);

            //custom
            string customConfigServiceUrl = ConfigurationManager.AppSettings["CustomConfigService"];
            var rpcClient_customConfigService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.DomainFormat(SiteCommon.ProtocolFormat(customConfigServiceUrl)), timeout: 60000);
            rpcClient_customConfigService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.Custom.Client.APIClient.Init(rpcClient_customConfigService);

        }

        private static void rpcClient_GiftService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void rpcClient_GiftService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void rpcClient_GiftService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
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