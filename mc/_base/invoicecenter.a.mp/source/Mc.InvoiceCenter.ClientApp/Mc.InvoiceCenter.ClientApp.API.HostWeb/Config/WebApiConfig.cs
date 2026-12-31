using Newtonsoft.Json.Converters;
using Raven.AspNet.WebApiExtensions.Route;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore.Config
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
            jsonMediaTypeFormatters.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/plain"));
            jsonMediaTypeFormatters.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/x-www-form-urlencoded"));
            jsonMediaTypeFormatters.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/xml"));
            MediaTypeFormatters = new[] { jsonMediaTypeFormatters };
        }

        public static void Register(HttpConfiguration config)
        {
            // Web API 配置和服务

            // Web API 路由
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional },
                namespaces: new string[] { "Mc.InvoiceCenter.ClientApp.API.HostCore.Controllers" }
            );

            config.Formatters.Add(new Raven.AspNet.WebApiExtensions.Formatters.MsgPackFormatter());
            // 默认返回Json数据
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/plain"));
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
            config.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });
        }
    }
}
