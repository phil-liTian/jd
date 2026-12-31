using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Owin;
using System.Web.Http;
using Mc.Promotion.WebAPP.API.HostCore.Config;
using Mc.Util;
using Raven.Rpc.Tracing.Owin;

//[assembly: OwinStartup(typeof(Mc.Promotion.WebAPP.API.HostCore.Startup))]

namespace Mc.Promotion.WebAPP.API.HostCore
{
    public class Startup
    {
        // This code configures Web API. The Startup class is specified as a type
        // parameter in the WebApp.Start method.
        public void Configuration(IAppBuilder appBuilder)
        {
            // Configure Web API for self-host. 
            HttpConfiguration config = new HttpConfiguration();

            WebApiConfig.Register(config);
            FilterConfig.RegisterGlobalFilters(config.Filters);

            RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            appBuilder.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
                rabbitMqConfig.hostName,
                rabbitMqConfig.username,
                rabbitMqConfig.password,
                new Loger())
            );
            ServiceConfig.Init();
            appBuilder.UseWebApi(config);
        }
    }
    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }
}
