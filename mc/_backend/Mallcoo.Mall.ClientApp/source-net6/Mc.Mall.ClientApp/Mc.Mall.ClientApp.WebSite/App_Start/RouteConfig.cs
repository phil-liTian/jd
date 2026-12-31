using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Mall.ClientApp.WebSite
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            //routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //// routes.MapRoute(
            ////    name: "Template_default",
            ////    url: "Template/{mid}/{controller}/{action}/{id}",
            ////    defaults: new { id = UrlParameter.Optional },
            ////    namespaces: new string[] { "Mc.Mall.ClientApp.WebSite.Areas.Template.Controllers" }
            ////);

            //routes.MapRoute(
            //    name: "Invoke",
            //    url: "Test/{action}",
            //    defaults: new { controller = "Test", action = "Invoke" },
            //    namespaces: new string[] { "Mc.Mall.ClientApp.WebSite.Controllers" }
            //);

            //routes.MapRoute(
            //    name: "WXPay",
            //    url: "Pay/{action}",
            //    defaults: new { controller = "Pay", action = "WXPay" },
            //    namespaces: new string[] { "Mc.Mall.ClientApp.WebSite.Controllers" }
            //);
            
            //routes.MapRoute(
            //    name: "Service",
            //    url: "Service/{action}/{id}",
            //    defaults: new { controller = "Service", id = UrlParameter.Optional },
            //    namespaces: new string[] { "Mc.Mall.ClientApp.WebSite.Controllers" }
            //);

            //routes.MapRoute(
            //    name: "Default",
            //    url: "{mid}/{controller}/{action}/{id}",
            //    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
            //    namespaces: new string[] { "Mc.Mall.ClientApp.WebSite.Controllers" }
            //);

            ////JSON时间格式化
            //GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'/'MM'/'dd' 'HH':'mm':'ss" });
        }
    }
}
