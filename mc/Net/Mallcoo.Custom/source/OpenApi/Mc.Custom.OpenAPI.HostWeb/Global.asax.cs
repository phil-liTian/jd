using Mc.Custom.OpenAPI.HostWeb.Config;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace Mc.Custom.OpenAPI.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters);
            TracingConfig.UseTracingContext(
                  new Raven.Rpc.Tracing.Record.TracingRecordKafka(Util.Config.TracingLogKafkaBroker),
                  Util.Config.SystemID,
                  Util.Config.SystemName,
                  Util.Config.EnvironmentType
              );
            ServiceConfig.Init();
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
