using Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Filters;
using Newtonsoft.Json.Converters;
using System.Net.Http.Headers;
using System.Web.Http;

namespace Mc.MPUserIdentity.OAuthService.HostWeb
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // 默认返回Json数据
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));

            // Web API 配置和服务

            // Web API 路由
            config.MapHttpAttributeRoutes();
            config.Filters.Add(new ExceptionProcessAttribute());

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                //routeTemplate: "api/{controller}/{id}",
                routeTemplate: "api/{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional },
                namespaces: new string[] { "Mc.MPUserIdentity.OAuthService.HostWeb.Areas.Api.Controllers" }
            );

            //JSON时间格式化
            GlobalConfiguration.Configuration.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy'-'MM'-'dd' 'HH':'mm':'ss" });
        }
    }
}
