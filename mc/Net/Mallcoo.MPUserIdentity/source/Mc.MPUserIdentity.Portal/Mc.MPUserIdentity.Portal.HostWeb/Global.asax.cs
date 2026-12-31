using Mc.MPUserIdentity.Portal.HostWeb.Util;
using Mc.Util;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.MPUserIdentity.Portal.HostWeb
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            //RabbitMQConfig rabbitMqConfig = new RabbitMQConfig("RabbitMQ_TraceLogs");
            //TracingConfig.UseTracingContext(new Raven.Rpc.Tracing.Record.TracingRecordRabbitmq(
            //    rabbitMqConfig.hostName,
            //    rabbitMqConfig.username,
            //    rabbitMqConfig.password,
            //    new Loger())
            //);

            #region kafka
            TracingConfig.UseTracingContext(
            new Raven.Rpc.Tracing.Record.TracingRecordKafka(CommonBLL.TracingLogKafkaBroker),
                CommonBLL.SystemID,
                CommonBLL.SystemName,
                CommonBLL.EnvironmentType
            );
            #endregion

            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            AuthService.Client.AuthAPIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.CommonBLL.SiteDomain_CMSAuthService));
            Mc.ClientUser.Service.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.CommonBLL.Service_User));
            Mc.Mall.Client.APIClient.Init(new Raven.Rpc.HttpProtocol.RpcHttpClient(Util.CommonBLL.Service_Mall));
        }
    }
}
