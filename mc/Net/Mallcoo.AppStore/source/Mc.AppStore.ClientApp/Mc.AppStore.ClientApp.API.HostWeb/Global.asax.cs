using Mc.AppStore.ClientApp.API.HostCore.Config;
using Mc.AppStore.ClientApp.API.HostCore.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace Mc.AppStore.ClientApp.API.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {

            HttpConfiguration config = GlobalConfiguration.Configuration;


            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(config.Filters);
            TracingConfig.UseTracingContext(
               new Raven.Rpc.Tracing.Record.TracingRecordKafka(Config.TracingLogKafkaBroker),
               Config.SystemID,
               Config.SystemName,
               Config.EnvironmentType.ToString()
            );
            //ServiceConfig.Init();

            var rpcClient_MallService = new RpcHttpClient(Config.SiteDomain_MallService, timeout: 3000);
            //rpcClient_MallService.RegistTracing(TraceExtensionAct: TraceExtensionAct);
            Mc.Mall.Client.APIClient.Init(rpcClient_MallService);


        }
    }
}
