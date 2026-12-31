using Mc.Custom.ClientApp.API.HostCore.Config;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Raven.Rpc.Tracing.Owin;
using Mc.Util;

namespace Mc.Custom.ClientApp.API.HostCore
{
    public class Startup
    {
        // This code configures Web API. The Startup class is specified as a type
        // parameter in the WebApp.Start method.
        public void Configuration(IAppBuilder appBuilder)
        {
            // Configure Web API for self-host. 
            HttpConfiguration config = new HttpConfiguration();
            if(Util.Config.EnvironmentType=="0")
            {
                SwaggerConfig.Register(config);
            }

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
