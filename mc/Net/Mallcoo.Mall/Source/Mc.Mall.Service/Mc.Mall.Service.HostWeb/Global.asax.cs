using Mc.Mall.Service.HostCore.Config;
using Mc.Mall.Service.HostCore.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace Mc.Mall.Service.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            HttpConfiguration config = GlobalConfiguration.Configuration;
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(config.Filters);
            TracingConfig.UseTracingContext(
               new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
               WebConfig.SystemID,
               WebConfig.SystemName,
               WebConfig.EnvironmentType.ToString()
            );
            ServiceConfig.Init();
        }
    }
}
