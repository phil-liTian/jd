using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Http;
using Newtonsoft.Json.Converters;
namespace Mc.Custom.ClientApp.WebSite
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                 name: "Default",
                 url: "{mid}/{controller}/{action}/{id}",
                 defaults: new { controller = "", action = "", id = UrlParameter.Optional },
                 constraints: new { mid = @"\d+" }
             );

            routes.MapRoute(
                name: "SzWxc",
                url: "{mid}/{controller}/{action}/{ps}/{mc}/{fn}",
                defaults: new { controller = "Point", action = "Wxqr" },
                constraints: new { mid = @"\d+" }
            );

            routes.MapRoute(
                 name: "common",
                 url: "{controller}/{action}/{id}",
                 defaults: new { controller = "", action = "", id = UrlParameter.Optional }
             );

            //JSON时间格式化
            GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
        }
    }
}
