using Raven.Rpc.Tracing.WebHost;
using ShoppingMall.ClientApp.Service.HostWeb.Core;
using System.Web.Http;

namespace ShoppingMall.ClientApp.Service.HostWeb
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

            //初始化配置信息
            WebConfig.Init();

            ServiceConfig.Init();

            //Mc.UniqueCode.Client.UniqueCodeAPIClient.Init(Core.WebConfig.SiteDomain_UniqueCodeService);
        }
    }
}
