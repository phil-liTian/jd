using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WuYue.WeChat.API.Config
{
    public class ServiceConfig
    {
        public static void Init()
        {
            // 用户登陆权限
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.SiteDomain_CMSAuthService));
            // 商场基础服务
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.MallService));
            //BIAPI
            WuYue.WeChat.BI.APIClient.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.Config.BI_API, timeout: 150000), Util.Config.EnvironmentType, Util.Config.BI_ProjectID);
        }
    }
}