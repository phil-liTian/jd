using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.Mall.MP.WebSite
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            System.Diagnostics.Debugger.Break();

            #region kafka
            TracingConfig.UseTracingContext(
            new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
            WebConfig.SystemID,
            WebConfig.SystemName,
            WebConfig.EnvironmentType
            );
            #endregion

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            ServiceConfig.Init();
            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");
        }
    }
}
