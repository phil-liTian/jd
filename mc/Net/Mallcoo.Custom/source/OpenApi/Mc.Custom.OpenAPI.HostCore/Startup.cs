using Mc.Custom.OpenAPI.HostCore.Config;
using Mc.Util;
using Owin;
using Raven.Rpc.Tracing.Owin;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.OpenAPI.HostCore
{
    public class Startup
    {
        public void Configuration(IAppBuilder appBuilder)
        {
            HttpConfiguration config = new HttpConfiguration();

            WebApiConfig.Register(config);
            FilterConfig.RegisterGlobalFilters(config.Filters);

            TracingConfig.UseTracingContext(
                 new Raven.Rpc.Tracing.Record.TracingRecordKafka(Util.Config.TracingLogKafkaBroker),
                 Util.Config.SystemID,
                 Util.Config.SystemName,
                 Util.Config.EnvironmentType
             );

            ServiceConfig.Init();
            appBuilder.UseWebApi(config);
        }
    }

}
