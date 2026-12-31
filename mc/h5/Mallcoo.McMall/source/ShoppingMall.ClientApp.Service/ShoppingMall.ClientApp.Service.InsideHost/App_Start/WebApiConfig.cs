using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using Newtonsoft.Json.Serialization;
using System.Net.Http.Headers;
using System.Net.Http.Formatting;
using Newtonsoft.Json.Converters;

namespace ShoppingMall.ClientApp.Service.InsideHost
{
    public static class WebApiConfig
    {
        private static JsonMediaTypeFormatter jsonMediaTypeFormatters = new JsonMediaTypeFormatter();
        public static MediaTypeFormatter[] MediaTypeFormatters
        {
            get; private set;
        }

        static WebApiConfig()
        {
            jsonMediaTypeFormatters.SupportedMediaTypes.Add(new System.Net.Http.Headers.MediaTypeHeaderValue("text/plain"));
            MediaTypeFormatters = new[] { jsonMediaTypeFormatters };
        }
        public static void Register(HttpConfiguration config)
        {
            // Web API 配置和服务

            // 默认返回Json数据
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));

            FilterConfig.RegisterGlobalFilters(config.Filters);

            // Web API 路由
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/plain"));
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
            config.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy/MM/dd HH:mm:ss" });
        }
    }
}
