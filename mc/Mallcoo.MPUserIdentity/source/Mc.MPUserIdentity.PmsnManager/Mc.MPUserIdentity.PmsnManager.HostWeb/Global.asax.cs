using Mc.MPUserIdentity.AuthService.Client;
using Mc.MPUserIdentity.PmsnManager.HostWeb.App_Start;
using Mc.MPUserIdentity.PmsnManager.HostWeb.Core;
using Mc.Util;
using Raven.Rpc.HttpProtocol.Tracing;
using Raven.Rpc.Tracing.WebHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            #region kafka
            TracingConfig.UseTracingContext(
            new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                WebConfig.SystemID,
                WebConfig.SystemName,
                WebConfig.EnvironmentType
            );
            #endregion
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            var authClient = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.SiteDomain_CMSAuthService);
            authClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            AuthAPIClient.Init(authClient);

            //初始化[OPService服务]
            var opServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_OPService, timeout: 40000);
            opServiceRhc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            OPService.Client.APIClient.Init(opServiceRhc);
            //初始化开放平台接口
            var openServiceRhc = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_OPenService);
            openServiceRhc.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            Mc.OpenPlatform.Service.Client.APIClient.Init(openServiceRhc);
            //第三方认证接口服务
            var iauthService = new Raven.Rpc.HttpProtocol.RpcHttpClient(WebConfig.Service_IAuth);
            iauthService.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, WebConfig.EnvironmentType);
            MC.MPUser.IAuth.Client.APIClient.Init(iauthService);

            Mallcoo.BzLog.RMQ.RabbitMQClient.Init("RabbitMQ_BzLog");
        }
    }
}
