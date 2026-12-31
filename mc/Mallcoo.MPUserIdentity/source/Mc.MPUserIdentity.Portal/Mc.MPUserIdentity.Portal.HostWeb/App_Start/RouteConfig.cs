using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.MPUserIdentity.Portal.HostWeb
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Login",
                url: "{action}/{id}",
                constraints: new { action = "Login|LoginOut|NoPermission" },
                defaults: new { controller = "Home", id = UrlParameter.Optional }
            );

            //routes.MapRoute(
            //    name: "LoginOut",
            //    url: "LoginOut",
            //    defaults: new { controller = "Home", action = "LoginOut", id = UrlParameter.Optional }
            //);

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Login", id = UrlParameter.Optional }
            );
        }
    }
}
