using OuterApi.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace OuterApi
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {

            App_Start.ServiceConfig.Init();
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            //FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters);
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(Config.TracingLogKafkaBroker),
                Config.SystemID,
                Config.SystemName,
                Config.EnvironmentType
            );
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
