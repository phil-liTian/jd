using Raven.Rpc.HttpProtocol.Tracing;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

namespace Mc.AppStore.ClientApp.WebSite
{
    public class ServiceConfig
    {
        public static void Init()
        {
            var rpcClient_AppstoreService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_AppstoreService);
            Mc.AppStore.Client.APIClient.Init(rpcClient_AppstoreService);
        }
    }
}