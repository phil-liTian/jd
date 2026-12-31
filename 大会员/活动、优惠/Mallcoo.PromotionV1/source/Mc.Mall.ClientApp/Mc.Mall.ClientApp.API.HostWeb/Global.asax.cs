using Mc.Mall.ClientApp.API.HostCore;
using Mc.Mall.ClientApp.API.HostCore.Config;
using Mc.Mall.ClientApp.API.HostCore.Lib;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace Mc.Mall.ClientApp.API.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            HttpConfiguration config = GlobalConfiguration.Configuration;

            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters);

            TracingConfig.UseTracingContext(
               new Raven.Rpc.Tracing.Record.TracingRecordKafka(Config.TracingLogKafkaBroker),
               Config.SystemID,
               Config.SystemName,
               Config.EnvironmentType.ToString()
            );
            ServiceConfig.Init();
        }
    }
}
