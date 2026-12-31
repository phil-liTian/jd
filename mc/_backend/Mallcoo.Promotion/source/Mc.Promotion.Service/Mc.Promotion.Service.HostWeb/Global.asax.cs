using Mc.Promotion.Service.HostCore.App_Start;
using Mc.Promotion.Service.HostCore.Core;
using Raven.Rpc.Tracing.WebHost;
using System.Web.Http;

namespace Mc.Promotion.Service.HostWeb
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            HttpConfiguration config = GlobalConfiguration.Configuration;
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalConfiguration.Configuration.Filters);


            TracingConfig.UseTracingContext(
               new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
               WebConfig.SystemID,
               WebConfig.SystemName,
               WebConfig.EnvironmentType.ToString()
            );

            ServiceConfig.Init();

            HF.Staging.Client.Factories.StagingServiceFactory.InitAsync(WebConfig.TSPAppID).Wait();
            
            //HF.Staging.Client.Factories.StagingServiceFactory.InitAsync("{TSP.AppID}").Wait();
        }
    }
}
