using System;
using System.Web;
using System.Web.Mvc;
using Mc.MPUserIdentity.AuthService.Client;
using System.Web.Routing;

namespace Mc.AppStore.ClientApp.WebSite
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();
            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));
        }
    }
}
