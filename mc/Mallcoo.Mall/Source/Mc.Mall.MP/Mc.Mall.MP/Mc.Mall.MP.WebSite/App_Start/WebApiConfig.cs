using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json.Converters;
using Raven.AspNet.WebApiExtensions.Route;
using System.Web.Http.Cors;

namespace Mc.Mall.MP.WebSite
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // 默认返回Json数据
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));

             //跨域配置(不作用)
             //config.EnableCors(new EnableCorsAttribute("*", "*", "*"));

            // Web API 路由
            //config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{action}",
                defaults: new { id = RouteParameter.Optional },
                namespaces: new string[] { "Mc.Mall.MP.WebSite.Areas.API.Controllers" }
            );
            //JSON时间格式化
            GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
        }
    }
}
