using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Raven.AspNet.WebApiExtensions.Route;
using Newtonsoft.Json.Converters;
using System.Net.Http.Formatting;
using Raven.Rpc.Tracing.WebHost;

namespace Mc.Park.DiscountService.HostCore.Config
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

            // Web API 路由
            config.MapHttpAttributeRoutes();


            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional },
                namespaces: new string[] { "Mc.Park.DiscountService.HostCore.Controllers" }
            );

            config.Formatters.Add(new Raven.AspNet.WebApiExtensions.Formatters.MsgPackFormatter());
            // 默认返回Json数据
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/plain"));
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
            config.Formatters.JsonFormatter.SerializerSettings.Converters.Add(new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss" });

            //把tracing从Global.asax中移到这里来
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(Util.Config.TracingLogKafkaBroker),
                Util.Config.SystemID,
                Util.Config.SystemName,
                Util.Config.EnvironmentType
            );

            //Service.ServiceConfig.Init(Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);
            HostCore.Config.ServiceConfig.Init();

        }
    }
}
