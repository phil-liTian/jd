using Mc.Coupon.Weixin.WebApi.Core;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebApi
{
    public class WebApiApplication : System.Web.HttpApplication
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
