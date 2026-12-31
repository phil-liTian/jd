using Mc.ZGDiscount.Service.Client;
using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.Content.Service.HostWeb.Core
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 资格核心
            string parkDiscountServiceUrl =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscountService"];
            var rpcClient_ParkDiscountService = new Raven.Rpc.HttpProtocol.RpcHttpClient(parkDiscountServiceUrl, timeout: 5000);
            rpcClient_ParkDiscountService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            ServiceClient.Init(rpcClient_ParkDiscountService);

            // 查询用户 ClientUser.Service
            string userServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["UserCenterService"];
            var rpcClient_userService = new Raven.Rpc.HttpProtocol.RpcHttpClient(userServiceUrl, timeout: 5000);
            rpcClient_userService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.ClientUser.Service.Client.APIClient.Init(rpcClient_userService);

            // 商场
            string mallServiceUrl = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["MallService"];
            var mallServiceClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(mallServiceUrl, timeout: 5000);
            mallServiceClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType.ToString());
            Mc.Mall.Client.APIClient.Init(mallServiceClient);

        }

        private static void RpcClient_UserCenterService_OnError(Exception ex, System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnResponse(System.Net.Http.HttpResponseMessage response, Raven.Rpc.HttpProtocol.RpcContext rpcContext)
        {
            ;
        }

        private static void RpcClient_UserCenterService_OnRequest(System.Net.Http.HttpRequestMessage request, Raven.Rpc.HttpProtocol.RpcContext rpcContex)
        {
            ;
        }
    }
}