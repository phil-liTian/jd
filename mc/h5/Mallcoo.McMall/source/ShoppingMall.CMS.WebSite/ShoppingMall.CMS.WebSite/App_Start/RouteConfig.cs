using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Services.Protocols;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    /// 路由配置
    /// </summary>
    public class RouteConfig
    {
        /// <summary>
        /// 注册默认路由
        /// </summary>
        /// <param name="routes"></param>
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional },
                constraints: new { id = @"\d*" },
                namespaces: new string[1] { "ShoppingMall.CMS.WebSite.Controllers" }
            );

            routes.MapRoute(
                name: "PCL",
                url: "PCL/{controller}/{action}/{id}",
                defaults: new { controller = "PCLProduct", action = "Index", id = UrlParameter.Optional }
            );

        }
    }
}
