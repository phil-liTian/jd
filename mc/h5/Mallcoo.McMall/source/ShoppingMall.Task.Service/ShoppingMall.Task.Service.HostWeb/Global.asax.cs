using Raven.Rpc.Tracing.WebHost;
using ShoppingMall.Task.OrderService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace ShoppingMall.Task.Service.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //Ω”»ÎTracing
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                WebConfig.SystemID,
                WebConfig.SystemName,
                WebConfig.EnvironmentType.ToString()
            );

            GlobalConfiguration.Configure(WebApiConfig.Register);
            StartInit.InitService();
        }
    }
}
