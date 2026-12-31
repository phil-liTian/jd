using Mc.InvoiceCenter.ClientApp.API.HostCore.Config;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Raven.Rpc.Tracing.Owin;
using Mc.Util;

namespace Mc.InvoiceCenter.ClientApp.API.HostCore
{
    public class Startup
    {
        public void Configuration(IAppBuilder appBuilder)
        {
            HttpConfiguration config = new HttpConfiguration();

            WebApiConfig.Register(config);
            FilterConfig.RegisterGlobalFilters(config.Filters);

            RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            appBuilder.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
               rabbitMqConfig.hostName,
               rabbitMqConfig.username,
               rabbitMqConfig.password,
               new Loger()), Util.Config.SystemID, Util.Config.SystemName, Util.Config.EnvironmentType);

            ServiceConfig.Init();
            appBuilder.UseWebApi(config);
        }
    }

    public class Loger : Mc.Util.Loger, Raven.Rpc.Tracing.Record.RabbitMQ.ILoger
    {
    }
}
