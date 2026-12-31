using Mc.InvoiceCenter.MP.WebSite;
using Mc.MPUserIdentity.AuthService.Client;
using System;
using System.Configuration;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Invoice.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();

            AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService));
        }
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            Response.Redirect("https://mp.mallcoo.cn/error.html?msg=" + HttpUtility.UrlEncode(ex.Message));
            //if (ex is HttpException)
            //{
            //    Response.Redirect("//m.mallcoo.cn/a/home/error.html?msg=" + HttpUtility.UrlEncode("Code:" + ((HttpException)ex).GetHttpCode()));
            //}
        }
    }
}
