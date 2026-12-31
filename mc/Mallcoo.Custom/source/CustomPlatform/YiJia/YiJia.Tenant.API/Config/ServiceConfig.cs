using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace YiJia.Tenant.API.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            if (Util.Config.EnvironmentType == "0")
            {
                Service.BaseServive.Init(10296, true);
            }
            else
            {
                Service.BaseServive.Init(10229);
            }
            // 用户登陆权限
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.SiteDomain_CMSAuthService));
            // 商场基础服务
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.MallService));
            //BIAPI
            Mc.Custom.BIAPIClient.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.BI_API, timeout: 120000), new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.BI_OpenAPI, timeout: 120000), Util.Config.EnvironmentType);
        }
    }
}