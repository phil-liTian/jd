using Mc.Mall.Service.HostCore.Config;
using Mc.Util;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Raven.Rpc.Tracing.Owin;
using Raven.Rpc.HttpProtocol.Tracing;

namespace Mc.Mall.Service.HostCore
{
    public class Startup
    {
        // This code configures Web API. The Startup class is specified as a type
        // parameter in the WebApp.Start method.
        public void Configuration(IAppBuilder appBuilder)
        {
            // Configure Web API for self-host. 
            HttpConfiguration config = new HttpConfiguration();
            //config.Routes.MapHttpRoute(
            //    name: "DefaultApi",
            //    routeTemplate: "api/{controller}/{action}/{id}",
            //    defaults: new { id = RouteParameter.Optional }
            //);

            //// 默认返回Json数据
            //config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));

            //var bson = new BsonMediaTypeFormatter();
            //bson.SupportedMediaTypes.Add(new MediaTypeHeaderValue("application/bson"));
            //config.Formatters.Add(bson);

            RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            appBuilder.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
                rabbitMqConfig.hostName,
                rabbitMqConfig.username,
                rabbitMqConfig.password,
                new Loger())
            );

            WebApiConfig.Register(config);
            FilterConfig.RegisterGlobalFilters(config.Filters);
            SwaggerConfig.Register();
            Raven.Serializer.WithNewtonsoft.NewtsJsonSerializer.DefalutSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss.fff";
        }
    }

    public class Loger : Mc.Util.Loger, Raven.Rpc.Tracing.Record.RabbitMQ.ILoger
    { }
}
