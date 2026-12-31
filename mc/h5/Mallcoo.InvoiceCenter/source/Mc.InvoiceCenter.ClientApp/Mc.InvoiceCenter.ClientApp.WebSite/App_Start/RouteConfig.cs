using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.InvoiceCenter.ClientApp.WebSite
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{mid}/{controller}/{action}/{id}",
                defaults: new { controller = "Invoice", action = "List", id = UrlParameter.Optional },
                constraints: new { mid = @"\d+" }
            );

            routes.MapRoute(
                name: "HeardDefault",
                url: "{controller}/{action}",
                defaults: new { controller = "Test", action = "Invoke" }
            );

            //JSON时间格式化
            //GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
        }
    }
}
