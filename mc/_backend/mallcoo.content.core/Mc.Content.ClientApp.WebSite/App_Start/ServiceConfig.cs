using Mc.Mobile.WebSite.Util;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Content.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            //ContentService
            var rpcClient_ContentService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.SiteDomain_API));
            rpcClient_ContentService.OnRequest += RpcClient_ContentService_OnRequest;
            rpcClient_ContentService.OnResponse += RpcClient_ContentService_OnResponse;
            rpcClient_ContentService.OnError += RpcClient_ContentService_OnError;
            //rpcClient_ContentService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Client.APIClient.Init(rpcClient_ContentService);
            Client.APIClient.GetInstance.RegisterTokenFunc(() => 
            {
                return HttpContextData.Token;
            });

            //ApiService
            var rpcClient_ApiService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(WebConfig.ApiSiteUrl));
            rpcClient_ApiService.OnRequest += RpcClient_ApiService_OnRequest;
            rpcClient_ApiService.OnResponse += RpcClient_ApiService_OnResponse;
            rpcClient_ApiService.OnError += RpcClient_ApiService_OnError;
            //rpcClient_ApiService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Util.McApi.Init(rpcClient_ApiService);

            //usercenter
            string userServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_UserCenterService = new Raven.Rpc.HttpProtocol.RpcHttpClient(SiteCommon.ProtocolFormat(userServiceUrl), timeout: 60000);
            rpcClient_UserCenterService.OnRequest += RpcClient_UserCenterService_OnRequest;
            rpcClient_UserCenterService.OnResponse += RpcClient_UserCenterService_OnResponse;
            rpcClient_UserCenterService.OnError += RpcClient_UserCenterService_OnError;
            //rpcClient_UserCenterService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_UserCenterService);

        }

        private static void RpcClient_ContentService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ContentService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ContentService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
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

        private static void RpcClient_ParkDiscountService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ParkDiscountService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_ParkDiscountService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }
    }
}