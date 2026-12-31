using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Raven.Rpc.Tracing.Owin;
using Mc.Util;
using Mc.MPUserIdentity.AuthService.HostCore.Util;
using System.Configuration;

namespace Mc.MPUserIdentity.AuthService.HostCore
{
    public class Startup
    {
        public void Configuration(IAppBuilder appBuilder)
        {
            HttpConfiguration config = new HttpConfiguration();


            WebApiConfig.Register(config);
            RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            #region kafka
            Raven.Rpc.Tracing.WebHost.TracingConfig.UseTracingContext(
            new Raven.Rpc.Tracing.Record.TracingRecordKafka(ConfigurationManager.AppSettings["TracingLogKafkaBroker"]),
                Config.SystemID,
                Config.SystemName,
                Config.EnvironmentType
            );
            #endregion
            //初始销控系统接口
            Mallcoo.PMS.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(ConfigurationManager.AppSettings["PmsServiceUrl"]));
            appBuilder.UseWebApi(config);
        }
    }
}
