using Mc.Mall.ClientApp.API.HostCore.Config;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Raven.Rpc.Tracing.Owin;
using Mc.Util;
using Mc.CardVoucher.Service.Client;
using Raven.Rpc.HttpProtocol;


namespace Mc.Mall.ClientApp.API.HostCore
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

            #region Kafka
            appBuilder.UseTracingContext(
               new Raven.Rpc.Tracing.Record.TracingRecordKafka(Lib.Config.TracingLogKafkaBroker),
               Lib.Config.SystemID,
               Lib.Config.SystemName,
               Lib.Config.EnvironmentType
            );
            #endregion
            #region RabbitMq
            //RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            //appBuilder.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
            //    rabbitMqConfig.hostName,
            //    rabbitMqConfig.username,
            //    rabbitMqConfig.password,
            //    new Loger()), 
            //    Lib.Config.SystemID, 
            //    Lib.Config.SystemName, 
            //    Lib.Config.EnvironmentType
            //);
            #endregion
            ServiceConfig.Init();
            appBuilder.UseWebApi(config);
        }
    }


    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }
}
