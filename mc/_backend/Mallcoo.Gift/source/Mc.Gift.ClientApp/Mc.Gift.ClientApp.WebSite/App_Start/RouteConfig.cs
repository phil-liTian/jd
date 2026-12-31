using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Http;
using Newtonsoft.Json.Converters;
namespace Mc.Gift.ClientApp.WebSite
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                 name: "Default",
                 url: "{mid}/{action}/{id}",
                 defaults: new { controller = "gift", action = "list", id = UrlParameter.Optional },
                 constraints: new { mid = @"^\d*$" }
             );

            routes.MapRoute(
                 name: "HeardDefault",
                 url: "{controller}/{action}",
                 namespaces: new[] { "Mc.Gift.ClientApp.WebSite.Controllers" }
            );

            //JSON时间格式化
            GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
        }
    }
}
