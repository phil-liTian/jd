using Raven.Rpc.Tracing.WebHost;
using ShoppingMall.Service.Core;
using ShoppingMall.Service.HostCore;
using ShoppingMall.Service.HostCore.App_Start;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //接入Tracing
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                WebConfig.SystemID,
                WebConfig.SystemName,
                WebConfig.EnvironmentType.ToString()
            );

            GlobalConfiguration.Configure(WebApiConfig.Register);
            
            ServiceConfig.Init();
        }
    }
}
