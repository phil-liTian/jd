using Mc.InvoiceCenter.ClientApp.API.HostCore.Config;
using Mc.InvoiceCenter.ClientApp.API.HostCore.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace Mc.InvoiceCenter.ClientApp.API.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {

            FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters);
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(Config.TracingLogKafkaBroker),
                Config.SystemID,
                Config.SystemName,
                Config.EnvironmentType
            );
            ServiceConfig.Init();
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
