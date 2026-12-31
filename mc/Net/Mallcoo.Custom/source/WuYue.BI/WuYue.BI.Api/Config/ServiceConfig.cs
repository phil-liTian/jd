using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WuYue.BI.Api.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 车场服务
            Mc.Park.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.SiteDomain_Park_API));
            // 用户登陆权限
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.SiteDomain_CMSAuthService));
            // 商场基础服务
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.MallService));
            //BIAPI
            var biHttpClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.BI_API, timeout: 150000);
            //biHttpClient.DefaultRequestHeaders.Add("Mallcoo-BI-Version", "1.0");
            WuYue.BI.BIAPIClient.APIClient.Init(biHttpClient, Util.Config.EnvironmentType, Util.Config.BI_ProjectID);
        }
    }
}