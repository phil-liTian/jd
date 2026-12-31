using Mc.Util;
using Raven.Rpc.HttpProtocol;
using Raven.Rpc.Tracing.WebHost;
using Raven.Rpc.HttpProtocol.Tracing;
using ShoppingMall.Mobile.WebSite.App_Start;
using ShoppingMall.Mobile.WebSite.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Mc.Mobile.WebSite.Util;

namespace ShoppingMall.Mobile.WebSite
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
             //接入Tracing
            TracingConfig.UseTracingContext(
                new Raven.Rpc.Tracing.Record.TracingRecordKafka(WebConfig.TracingLogKafkaBroker),
                WebConfig.SystemID,
                WebConfig.SystemName,
                BasicWebConfig.EnvironmentType.ToString()
            );

            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);

            BundleConfig.RegisterBundles(BundleTable.Bundles);
            BundleTable.EnableOptimizations = WebConfig.IsAssetsCompress;

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);

            ServiceConfig.Init();

            //opService
            var opServiceRPCClient = new RpcHttpClient(WebConfig.OpServiceUrl);
            opServiceRPCClient.RegistTracing(WebConfig.SystemID, WebConfig.SystemName, BasicWebConfig.EnvironmentType);
            Mc.OPService.Client.APIClient.Init(new RpcHttpClient(WebConfig.OpServiceUrl));
        }
    }
    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }
}
