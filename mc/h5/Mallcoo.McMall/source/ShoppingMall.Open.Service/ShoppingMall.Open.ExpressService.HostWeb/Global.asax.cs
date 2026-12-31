using Mallcoo.Extensions;
using Mc.HF.Staging.Client.Factories;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing.WebHost;
using ShoppingMall.Open.ExpressService.HostWeb.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;

namespace ShoppingMall.Open.ExpressService.HostWeb
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            //注册tracing
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(Core.WebConfig.TracingLogKafkaBroker),
                Core.WebConfig.SystemID,
                Core.WebConfig.SystemName,
                Core.WebConfig.EnvironmentType.ToString()
            );

            //初始化hangfire
            //StagingServiceFactory.InitAsync(Core.WebConfig.TSPAppID).Wait();
            var rpcClient_PayCenter = new RpcHttpClient(WebConfig.Service_PayCenter);
            Mc.PayCenter.Client.PayService.Init(rpcClient_PayCenter);

            var rpcClient_LiteApp = new RpcHttpClient(WebConfig.LiteApp_Service);
            Mallcoo.LiteApp.API.Client.LiteAppServiceClient.Init(rpcClient_LiteApp);
            NLogFactory.Init();
        }
    }
}
