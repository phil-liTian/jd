using Mallcoo.BzLog.Interfaces;
using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Gift.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));

            //Mc.OPService.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_OpService));
            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");
        }

        public class BzLog : ILogger
        {
            public void LogError(string errorMessage, Exception ex, object dataObj)
            {
                Mc.Util.LocalLog.GetInstance.LogError(errorMessage,ex);
            }
        }

    }
}