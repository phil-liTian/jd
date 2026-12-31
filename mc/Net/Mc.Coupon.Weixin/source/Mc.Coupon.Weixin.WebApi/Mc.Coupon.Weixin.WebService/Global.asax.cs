using Mc.Coupon.Weixin.WebService.Core;
using Raven.Rpc.Tracing.WebHost;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebService
{
    public class WebServiceApplication : System.Web.HttpApplication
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
            ServiceCoreConfig.InitShardServiceClient();
        }
    }
}
