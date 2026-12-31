using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace ShoppingMall.Mobile.WebSite
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
              "TestInvoke",
              "Test/{action}/{id}",
              new { controller = "Test", action = "Invoke", id = UrlParameter.Optional },
              new string[] { "ShoppingMall.Mobile.WebSite.Controllers" }
          );

            routes.MapRoute(
                "Default",
                "{mid}/{controller}/{action}/{id}",
                new { mid = 1, controller = "Home", action = "Index", id = UrlParameter.Optional },
                new string[] { "ShoppingMall.Mobile.WebSite.Controllers" }
            );

          
        }
    }
}
