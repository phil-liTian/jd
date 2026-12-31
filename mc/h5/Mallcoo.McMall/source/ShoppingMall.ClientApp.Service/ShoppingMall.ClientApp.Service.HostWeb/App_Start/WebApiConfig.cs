using Newtonsoft.Json.Converters;
using ShoppingMall.ClientApp.Service.HostWeb.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb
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
            config.Filters.Add(new CustomConfigurationAttribute());
            config.Filters.Add(new ExceptionProcessAttribute());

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
