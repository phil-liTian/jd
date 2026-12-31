using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Invite.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            Mc.OPService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_OpService));

            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");
            //WeiXin.McOpenApi.Init(WebConfig.OpenAPI);
        }

    }

    public class BzLog : Mallcoo.BzLog.Interfaces.ILogger
    {
        public void LogError(string errorMessage, Exception ex, object dataObj)
        {
            Mc.Util.LocalLog.GetInstance.LogError(errorMessage, ex);
        }
    }
}
