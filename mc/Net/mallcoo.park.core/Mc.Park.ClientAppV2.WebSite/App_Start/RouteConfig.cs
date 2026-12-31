using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNetCore.Mvc;
//using System.Web.Routing;
using System.Web.Http;
using Newtonsoft.Json.Converters;
namespace Mc.Park.ClientApp.WebSite
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            //routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            //routes.MapRoute(
            //    name: "Alipay",
            //    url: "Alipay/Query",
            //    defaults: new { controller = "Alipay", action = "Query", id = UrlParameter.Optional },
            //    namespaces: new string[] { "Mc.Park.ClientApp.WebSite.Controllers" }
            //);

            //routes.MapRoute(
            //    name: "Error",
            //    url: "Error/Error",
            //    defaults: new { controller = "Error", action = "Error", id = UrlParameter.Optional },
            //    namespaces: new string[] { "Mc.Park.ClientAppV3.WebSite.Controllers" }
            //);
            
            //routes.MapRoute(
            //    name: "TestInvoke",
            //    url: "Test/Invoke",
            //    defaults: new { controller = "Test", action = "Invoke", id = UrlParameter.Optional },
            //    namespaces: new string[] { "Mc.Park.ClientAppV3.WebSite.Controllers" }
            //);
            
            //routes.MapRoute(
            //    name: "ScanPay",
            //    url: "{mid}/{controller}_{action}",
            //    defaults: new { controller = "Qr", action = "F", id = UrlParameter.Optional }, 
            //    namespaces: new string[] { "Mc.Park.ClientApp.WebSite.Controllers" }

            //);

            //routes.MapRoute(
            //    name: "Default",
            //    url: "{mid}/{controller}/{action}/{id}",
            //    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
            //    namespaces: new string[] { "Mc.Park.ClientApp.WebSite.Controllers" }
            //);
            ////JSON时间格式化
            //GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
        }
    }
}
